using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;
using System.Windows.Forms;
using socialfeed.Forms;

namespace socialfeed
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.Run(new Login());
        }
    }
}
