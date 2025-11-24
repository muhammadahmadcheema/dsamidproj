using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using socialfeed.DL;
using socialfeed.Forms;

namespace socialfeed.BL
{
    public class Friends
    {
        public int UserId { get; private set; }
        public LinkedList<int> FriendsList { get; private set; } = new LinkedList<int>();

        public Friends(int userId)
        {
            UserId = userId;
            LoadFriends();
        }

        // Load friends from DB into linked list
        public void LoadFriends()
        {
            FriendsList.Clear();
            DataTable dt = DL.Friends.GetFriends(UserId);
            foreach (DataRow row in dt.Rows)
            {
                FriendsList.AddLast(Convert.ToInt32(row["friend_user_id"]));
            }
        }

        public bool AddFriend(int friendId)
        {
            if (FriendsList.Contains(friendId)) return false;

            bool added = DL.Friends.AddFriend(UserId, friendId);
            if (added)
            {
                FriendsList.AddLast(friendId);
            }
            return added;
        }

        public bool RemoveFriend(int friendId)
        {
            bool removed = DL.Friends.RemoveFriend(UserId, friendId);
            if (removed)
            {
                FriendsList.Remove(friendId);
            }
            return removed;
        }

        public List<int> GetFriendsSorted(bool latestFirst)
        {
            DataTable dt = DL.Friends.GetFriendsSorted(UserId, latestFirst);
            return dt.AsEnumerable().Select(r => Convert.ToInt32(r["friend_user_id"])).ToList();
        }

        public List<int> SearchFriends(string keyword)
        {
            DataTable dt = DL.Friends.GetFriendByKeyword(UserId, keyword);
            return dt.AsEnumerable().Select(r => Convert.ToInt32(r["user_id"])).ToList();
        }

        public List<int> GetUnaddedFriends()
        {
            DataTable dt = DL.Friends.GetAllUsersExcept(UserId);
            List<int> allUsers = dt.AsEnumerable().Select(r => Convert.ToInt32(r["user_id"])).ToList();

            var unadded = allUsers.Except(FriendsList).ToList();
            return unadded;
        }

        public void SortFriends(bool latestFirst)
        {
            DataTable dt = DL.Friends.GetFriendsSorted(UserId, latestFirst);
            FriendsList = new LinkedList<int>(dt.AsEnumerable()
                                                .Select(r => Convert.ToInt32(r["friend_user_id"])));
        }
    }
}
