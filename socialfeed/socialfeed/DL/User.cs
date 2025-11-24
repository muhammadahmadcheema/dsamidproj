using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using socialfeed.BL;
using System.Data;


namespace socialfeed.DL
{
    public class User
    {
        public static bool AddUserToDB(string username, string password, string fullname, string bio)
        {
            string insertQuery = "INSERT INTO users (username, password, fullname, bio) VALUES ('{0}','{1}','{2}','{3}')";
            insertQuery = String.Format(insertQuery, username, password, fullname, bio ?? "");
            int rowsAffected = SqlHelper.executeDML(insertQuery);
            return rowsAffected > 0;
        }

        public static bool UserExists(string username)
        {
            string query = $"SELECT * FROM users WHERE username = '{username}'";

            DataTable dt = SqlHelper.getDataTable(query);

            return dt.Rows.Count > 0;
        }


        public static DataTable GetAllUsers()
        {
            string query = "SELECT * FROM users";
            DataTable usersTable = SqlHelper.getDataTable(query);
            return usersTable;
        }

        public static bool UpdateUserInDB(int userId, string username, string password, string fullname, string bio)
        {
            string updateQuery = "UPDATE users SET username = '{0}', password = '{1}', fullname = '{2}', bio = '{3}' WHERE user_id = {4}";
            updateQuery = String.Format(updateQuery, username, password, fullname, bio ?? "", userId);
            int rowsAffected = SqlHelper.executeDML(updateQuery);
            return rowsAffected > 0;
        }

        public static bool DeleteUserFromDB(int userId)
        {
            string query = "DELETE FROM users WHERE user_id = " + userId;
            int rowsAffected = SqlHelper.executeDML(query);
            return rowsAffected > 0;
        }

        // Login method — returns DataTable from database
        public static DataTable LoginUser(string username, string password)
        {
            string query = $"SELECT * FROM users WHERE username='{username}' AND password='{password}'";
            DataTable dt = SqlHelper.getDataTable(query);
            return dt;
        }

        public static DataTable GetUser(string username, string password)
        {
            string query = "SELECT * FROM users WHERE username = '{0}' AND password = '{1}'";
            query = String.Format(query, username, password);

            DataTable dt = SqlHelper.getDataTable(query);
            return dt;
        }

        public static bool UserExistsForUpdate(string username, int userId)
        {
            string query = $"SELECT * FROM users WHERE username = '{username}' AND user_id <> {userId}";

            DataTable dt = SqlHelper.getDataTable(query);

            return dt.Rows.Count > 0;
        }


        public static bool UpdateUserInDB(int userId, string fullname, string username, string bio)
        {
            string query = $@"
        UPDATE users 
        SET fullname = '{fullname}', username = '{username}', bio = '{bio}' 
        WHERE user_id = {userId}
    ";

            int rows = SqlHelper.executeDML(query);
            return rows > 0;
        }

    }
}
