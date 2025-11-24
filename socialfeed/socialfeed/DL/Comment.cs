using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using socialfeed.BL;

namespace socialfeed.DL
{
    public class Comment
    {
        // Add comment to DB
        public static bool AddComment(int userId, int postId, string commentText)
        {
            string query = $"INSERT INTO comments (post_id, user_id, comment_text) VALUES ({postId}, {userId}, '{commentText}')";
            return SqlHelper.executeDML(query) > 0;
        }

        // Get comments for a post
        public static List<BL.Comment> GetCommentsByPost(int postId)
        {
            string query = $@"
                SELECT comments.*, users.fullname
                FROM comments
                JOIN users ON users.user_id = comments.user_id
                WHERE post_id = {postId}
                ORDER BY created_at ASC";

            DataTable dt = SqlHelper.getDataTable(query);
            List<BL.Comment> comments = new List<BL.Comment>();

            foreach (DataRow row in dt.Rows)
            {
                comments.Add(new BL.Comment
                {
                    CommentId = Convert.ToInt32(row["comment_id"]),
                    PostId = Convert.ToInt32(row["post_id"]),
                    UserId = Convert.ToInt32(row["user_id"]),
                    CommentText = row["comment_text"].ToString(),
                    CreatedAt = Convert.ToDateTime(row["created_at"]),
                    Fullname = row["fullname"].ToString()
                });
            }

            return comments;
        }
    }
}
