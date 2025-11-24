using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using socialfeed.DL;

namespace socialfeed.BL
{
    public static class PostQueue
    {
        private static Queue<Post> _queue = new Queue<Post>();

        public static void Enqueue(Post post)
        {
            _queue.Enqueue(post);
        }

        public static Post Dequeue()
        {
            if (_queue.Count > 0)
                return _queue.Dequeue();
            return null;
        }

        public static int Count()
        {
            return _queue.Count;
        }

        public static List<Post> GetAllPostsInQueue()
        {
            return new List<Post>(_queue);
        }

        public static bool CreatePost(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
                return false;

            // Create Post object
            Post newPost = new Post
            {
                UserId = UserSession.UserID,
                Content = content,
                Likes = 0,
                CreatedAt = DateTime.Now
            };

            // Enqueue post
            PostQueue.Enqueue(newPost);

            // Persist to DB immediately (optional)
            DL.Post.AddPost(newPost.UserId, newPost.Content);

            return true;
        }
    }
}
