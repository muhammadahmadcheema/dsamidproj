using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace socialfeed.DL
{
    public static class UserSession
    {
        public static int UserID { get; set; }
        public static string Username { get; set; }
        public static string Fullname { get; set; }
        public static string Bio { get; set; }

        public static void Clear()
        {
            UserID = 0;
            Username = null;
            Fullname = null;
            Bio = null;
        }
    }
}
