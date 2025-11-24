using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using socialfeed.DL;

namespace socialfeed.BL
{
    public class Comment
    {
        public int CommentId { get; set; }
        public int PostId { get; set; }
        public int UserId { get; set; }
        public string CommentText { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Fullname { get; set; }  // fetched from users table for display

        public Comment() { }

        public Comment(int commentId, int postId, int userId, string commentText, DateTime createdAt, string fullname)
        {
            CommentId = commentId;
            PostId = postId;
            UserId = userId;
            CommentText = commentText;
            CreatedAt = createdAt;
            Fullname = fullname;
        }

        // Create comment
        public static bool AddComment(int postId, string commentText)
        {
            if (string.IsNullOrWhiteSpace(commentText))
                return false;

            return DL.Comment.AddComment(UserSession.UserID, postId, commentText);
        }

        // Get comments by post
        public static List<Comment> GetCommentsByPost(int postId)
        {
            return DL.Comment.GetCommentsByPost(postId);
        }
    }
}
