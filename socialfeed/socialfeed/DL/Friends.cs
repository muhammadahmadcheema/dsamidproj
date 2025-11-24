using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace socialfeed.DL
{
    public class Friends
    {
        public static DataTable GetFriends(int userId)
        {
            string query = $"SELECT * FROM friends WHERE user_id={userId}";
            return SqlHelper.getDataTable(query);
        }

        public static bool AddFriend(int userId, int friendId)
        {
            string query = $"INSERT INTO friends (user_id, friend_user_id) VALUES ({userId},{friendId})";
            return SqlHelper.executeDML(query) > 0;
        }

        public static bool RemoveFriend(int userId, int friendId)
        {
            string query = $"DELETE FROM friends WHERE user_id={userId} AND friend_user_id={friendId}";
            return SqlHelper.executeDML(query) > 0;
        }

        public static DataTable GetFriendByKeyword(int userId, string keyword)
        {
            string query = $@"
                SELECT u.user_id, u.username, u.fullname
                FROM users u
                JOIN friends f ON u.user_id = f.friend_user_id
                WHERE f.user_id = {userId} AND (u.username LIKE '%{keyword}%' OR u.fullname LIKE '%{keyword}%')";
            return SqlHelper.getDataTable(query);
        }

        public static DataTable GetAllUsersExcept(int userId)
        {
            string query = $"SELECT * FROM users WHERE user_id <> {userId}";
            return SqlHelper.getDataTable(query);
        }

        public static DataTable GetFriendsSorted(int userId, bool latestFirst)
        {
            string order = latestFirst ? "DESC" : "ASC";
            string query = $"SELECT * FROM friends WHERE user_id={userId} ORDER BY created_at {order}";
            return SqlHelper.getDataTable(query);
        }


    }
}
