using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using socialfeed.BL;

namespace socialfeed.DL
{
    public class Post
    {
        public static bool AddPost(int userId, string content)
        {
            string query = "INSERT INTO posts (user_id, content) VALUES ({0}, '{1}')";
            query = String.Format(query, userId, content);
            return SqlHelper.executeDML(query) > 0;
        }

        public static DataTable GetAllPosts()
        {
            string query = @"
                SELECT posts.*, users.fullname 
                FROM posts
                JOIN users ON users.user_id = posts.user_id
                ORDER BY posts.created_at DESC";

            return SqlHelper.getDataTable(query);
        }

        public static bool LikePost(int postId)
        {
            string query = $"UPDATE posts SET likes = likes + 1 WHERE post_id = {postId}";
            return SqlHelper.executeDML(query) > 0;
        }

        // Add this inside PostDL
        public static bool UpdatePost(int postId, string newContent)
        {
            string query = $"UPDATE posts SET content = '{newContent}' WHERE post_id = {postId}";
            int rowsAffected = SqlHelper.executeDML(query);
            return rowsAffected > 0;
        }

        public static bool DeletePost(int postId)
        {
            string query = $"DELETE FROM posts WHERE post_id = {postId}";
            int rowsAffected = SqlHelper.executeDML(query);
            return rowsAffected > 0;
        }

        public static List<BL.Post> GetPostsByUser(int userId)
        {
            string query = $"SELECT * FROM posts WHERE user_id = {userId} ORDER BY created_at DESC";
            DataTable dt = SqlHelper.getDataTable(query);
            List<BL.Post> posts = new List<BL.Post>();

            foreach (DataRow row in dt.Rows)
            {
                posts.Add(new BL.Post
                {
                    PostId = Convert.ToInt32(row["post_id"]),
                    UserId = Convert.ToInt32(row["user_id"]),
                    Content = row["content"].ToString(),
                    Likes = Convert.ToInt32(row["likes"]),
                    CreatedAt = Convert.ToDateTime(row["created_at"])
                });
            }

            return posts;  // now matches return type
        }

        public static bool HasUserLiked(int userId, int postId)
        {
            string query = $"SELECT COUNT(*) FROM post_likes WHERE user_id={userId} AND post_id={postId}";
            int count = Convert.ToInt32(SqlHelper.ExecuteScalar(query));
            return count > 0;
        }

        public static void AddLike(int userId, int postId)
        {
            string insertLike = $"INSERT INTO post_likes(user_id, post_id) VALUES ({userId}, {postId})";
            SqlHelper.executeDML(insertLike);

            string updateCount = $"UPDATE posts SET likes = likes + 1 WHERE post_id = {postId}";
            SqlHelper.executeDML(updateCount);
        }


        public static void RemoveLike(int userId, int postId)
        {
            string deleteLike = $"DELETE FROM post_likes WHERE user_id={userId} AND post_id={postId}";
            SqlHelper.executeDML(deleteLike);

            string updateCount = $"UPDATE posts SET likes = likes - 1 WHERE post_id = {postId}";
            SqlHelper.executeDML(updateCount);
        }

        public static DataTable GetAllPostsSortedByLikes()
        {
            //    string query = @"
            //SELECT posts.*, users.fullname
            //FROM posts
            //JOIN users ON posts.user_id = users.user_id
            //ORDER BY posts.likes DESC, posts.created_at DESC";
            //    return SqlHelper.getDataTable(query);

            string query = @"
        SELECT posts.*, users.fullname
        FROM posts
        JOIN users ON posts.user_id = users.user_id";

            return SqlHelper.getDataTable(query);
        }

        public static DataTable GetAllPostsSortedByDate(bool latestFirst)
        {
            string order = latestFirst ? "DESC" : "ASC";
            string query = $@"
        SELECT posts.*, users.fullname
        FROM posts
        JOIN users ON users.user_id = posts.user_id
        ORDER BY posts.created_at {order}";
            return SqlHelper.getDataTable(query);
        }

    }
}
