using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using socialfeed.DL;

namespace socialfeed.BL
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Fullname { get; set; }
        public string Bio { get; set; }
        public User() { }

        public User(int userId, string username, string password, string fullname, string bio)
        {
            UserId = userId;
            Username = username;
            Password = password;
            Fullname = fullname;
            Bio = bio;
        }

        //public static bool Login(string username, string password, out string fullname)
        //{
        //    fullname = "";

        //    // Basic validation
        //    if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        //    {
        //        return false; // invalid input
        //    }

        //    // Call DL method
        //    DataTable dt = DL.User.LoginUser(username, password);

        //    if (dt.Rows.Count == 1)
        //    {
        //        fullname = dt.Rows[0]["fullname"].ToString();
        //        return true; // login successful
        //    }

        //    return false; // login failed
        //}

        public static bool Login(string username, string password, out int userId, out string fullname, out string bio)
        {
            userId = 0;
            fullname = "";
            bio = "";

            DataTable dt = DL.User.GetUser(username, password);

            if (dt.Rows.Count == 1)
            {
                userId = Convert.ToInt32(dt.Rows[0]["user_id"]);
                fullname = dt.Rows[0]["fullname"].ToString();
                bio = dt.Rows[0]["bio"].ToString();
                return true;
            }

            return false;
        }

        public static bool CreateUser(string username, string password, string fullname, string bio, out string message)
        {
            message = "";

            // Required fields
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(fullname))
            {
                message = "Username, password, and fullname are required.";
                return false;
            }

            // Optional: Password rule
            if (password.Length < 4)
            {
                message = "Password must be at least 4 characters.";
                return false;
            }

            if (DL.User.UserExists(username))
            {
                message = "Username already exists. Please choose another.";
                return false;
            }

            // If valid, call DL
            bool result = DL.User.AddUserToDB(username, password, fullname, bio);

            message = result ?
                       "User created successfully." :
                       "Failed to create user (username may already exist).";

            return result;
        }

        public static bool UpdateUser(int userId, string fullname, string username, string bio)
        {
            if (DL.User.UserExistsForUpdate(username, userId))
            {
                return false; // Username already used by someone else
            }

            return DL.User.UpdateUserInDB(userId, fullname, username, bio);
        }

        public static User GetUserById(int id)
        {
            DataTable dt = SqlHelper.getDataTable($"SELECT user_id, username, fullname FROM users WHERE user_id={id}");
            if (dt.Rows.Count == 0) return null;
            var row = dt.Rows[0];
            return new User
            {
                UserId = Convert.ToInt32(row["user_id"]),
                Username = row["username"].ToString(),
                Fullname = row["fullname"].ToString()
            };
        }
    }
    
}
