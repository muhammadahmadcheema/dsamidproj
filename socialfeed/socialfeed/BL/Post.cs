using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using socialfeed.DL;

namespace socialfeed.BL
{
    public class Post
    {
        public int PostId { get; set; }
        public int UserId { get; set; }
        public string Content { get; set; }
        public int Likes { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Fullname { get; set; }


        public Post() { }

        public Post(int postId, int userId, string content, int likes, DateTime createdAt)
        {
            PostId = postId;
            UserId = userId;
            Content = content;
            Likes = likes;
            CreatedAt = createdAt;
        }

        public static bool CreatePost(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
                return false;

            return DL.Post.AddPost(UserSession.UserID, content);
        }

        public static List<Post> GetPosts()
        {
            DataTable dt = DL.Post.GetAllPosts();

            List<Post> posts = new List<Post>();

            foreach (DataRow row in dt.Rows)
            {
                posts.Add(new Post
                {
                    PostId = Convert.ToInt32(row["post_id"]),
                    UserId = Convert.ToInt32(row["user_id"]),
                    Content = row["content"].ToString(),
                    Likes = Convert.ToInt32(row["likes"]),
                    CreatedAt = Convert.ToDateTime(row["created_at"]),
                    Fullname = row["fullname"].ToString()  // add this property to your Post model

                });
            }

            return posts;
        }

        public static bool Like(int postId)
        {
            return DL.Post.LikePost(postId);
        }

        // Add this inside PostBL
        public static bool UpdatePost(int postId, string newContent)
        {
            return DL.Post.UpdatePost(postId, newContent);
        }

        public static bool DeletePost(int postId)
        {
            return DL.Post.DeletePost(postId);
        }

        public static List<Post> GetPostsByUser(int userId)
        {
            return DL.Post.GetPostsByUser(userId);
        }

        public static void ToggleLike(int postId)
        {
            int userId = UserSession.UserID;

            if (DL.Post.HasUserLiked(userId, postId))
            {
                // Unlike
                DL.Post.RemoveLike(userId, postId);
            }
            else
            {
                // Like
                DL.Post.AddLike(userId, postId);
            }
        }

        public static List<Post> GetTrendingPosts()
        {
            //DataTable dt = DL.Post.GetAllPostsSortedByLikes();  // create this in DL
            //List<Post> posts = new List<Post>();

            //foreach (DataRow row in dt.Rows)
            //{
            //    posts.Add(new Post
            //    {
            //        PostId = Convert.ToInt32(row["post_id"]),
            //        UserId = Convert.ToInt32(row["user_id"]),
            //        Content = row["content"].ToString(),
            //        Likes = Convert.ToInt32(row["likes"]),
            //        CreatedAt = Convert.ToDateTime(row["created_at"]),
            //        Fullname = row["fullname"].ToString()
            //    });
            //}

            //return posts;

            DataTable dt = DL.Post.GetAllPostsSortedByLikes();

            List<Post> posts = new List<Post>();

            foreach (DataRow row in dt.Rows)
            {
                posts.Add(new Post
                {
                    PostId = Convert.ToInt32(row["post_id"]),
                    UserId = Convert.ToInt32(row["user_id"]),
                    Content = row["content"].ToString(),
                    Likes = Convert.ToInt32(row["likes"]),
                    CreatedAt = Convert.ToDateTime(row["created_at"]),
                    Fullname = row["fullname"].ToString()
                });
            }

            // Apply Bubble Sort (DSA requirement)
            BubbleSortByLikes(posts);

            return posts;
        }

        private static void BubbleSortByLikes(List<Post> posts)
        {
            int n = posts.Count;
            bool swapped;

            for (int i = 0; i < n - 1; i++)
            {
                swapped = false;

                for (int j = 0; j < n - i - 1; j++)
                {
                    // Sort by likes descending
                    if (posts[j].Likes < posts[j + 1].Likes)
                    {
                        var temp = posts[j];
                        posts[j] = posts[j + 1];
                        posts[j + 1] = temp;
                        swapped = true;
                    }
                }

                if (!swapped)
                    break;
            }
        }

        public static List<Post> SearchPostsByKeyword(string keyword)
        {
            string query = $"SELECT posts.*, users.fullname " +
                           $"FROM posts " +
                           $"JOIN users ON users.user_id = posts.user_id " +
                           $"WHERE posts.content LIKE '%{keyword}%'" +
                           $"ORDER BY posts.created_at DESC";

            DataTable dt = SqlHelper.getDataTable(query);
            List<Post> posts = new List<Post>();

            foreach (DataRow row in dt.Rows)
            {
                posts.Add(new Post
                {
                    PostId = Convert.ToInt32(row["post_id"]),
                    UserId = Convert.ToInt32(row["user_id"]),
                    Content = row["content"].ToString(),
                    Likes = Convert.ToInt32(row["likes"]),
                    CreatedAt = Convert.ToDateTime(row["created_at"]),
                    Fullname = row["fullname"].ToString()
                });
            }

            return posts;
        }

        public static List<Post> GetPostsSortedByDate(bool latestFirst)
        {
            DataTable dt = DL.Post.GetAllPostsSortedByDate(latestFirst);

            List<Post> posts = new List<Post>();
            foreach (DataRow row in dt.Rows)
            {
                posts.Add(new Post
                {
                    PostId = Convert.ToInt32(row["post_id"]),
                    UserId = Convert.ToInt32(row["user_id"]),
                    Content = row["content"].ToString(),
                    Likes = Convert.ToInt32(row["likes"]),
                    CreatedAt = Convert.ToDateTime(row["created_at"]),
                    Fullname = row["fullname"].ToString()
                });
            }

            return posts;
        }
    }
}
