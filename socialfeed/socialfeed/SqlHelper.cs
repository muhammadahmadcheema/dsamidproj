using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;


namespace socialfeed
{
        public class SqlHelper
        {
            public static string constring = "Server = localhost;Uid=root;Pwd=1234567890-=1234567890-=;Database=social_feed";
            public static int executeDML(string dml)
            {
                MySqlConnection con = new MySqlConnection(constring);
                con.Open();
                MySqlCommand cmd = new MySqlCommand(dml, con);
                int affectedRows = cmd.ExecuteNonQuery();
                con.Close();
                return affectedRows;
            }

            public static DataTable getDataTable(string sql)
            {
                MySqlConnection con = new MySqlConnection(constring);
                con.Open();
                MySqlCommand cmd = new MySqlCommand(sql, con);
                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                con.Close();
                return dt;
            }

            public static bool ExecuteTransaction(List<string> queries)
            {
                using (MySqlConnection conn = new MySqlConnection(constring))
                {
                    conn.Open();
                    using (MySqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            foreach (var query in queries)
                            {
                                ExecuteNonQuery(query, transaction, conn);
                            }

                            transaction.Commit();
                            return true;
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }

            public static int ExecuteNonQuery(string query, MySqlTransaction transaction = null, MySqlConnection conn = null)
            {
                bool localConnection = (conn == null);
                if (localConnection)
                    conn = new MySqlConnection(constring);

                if (transaction == null)
                    conn.Open();

                using (MySqlCommand cmd = new MySqlCommand(query, conn, transaction))
                {
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (localConnection)
                        conn.Close();

                    return rowsAffected;
                }
            }

            public static int ExecuteNonQuery(string query, List<MySqlParameter> parameters)
            {
                using (MySqlConnection conn = new MySqlConnection(constring))
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        if (parameters != null && parameters.Count > 0)
                        {
                            cmd.Parameters.AddRange(parameters.ToArray());
                        }

                        return cmd.ExecuteNonQuery();
                    }
                }
            }

            public static object ExecuteScalar(string query)
            {
                using (MySqlConnection conn = new MySqlConnection(constring))
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        return cmd.ExecuteScalar();
                    }
                }
            }

            public static List<object> GetColumnValues(string query, string columnName)
            {
                List<object> values = new List<object>();

                using (MySqlConnection con = new MySqlConnection(constring))
                {
                    con.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                values.Add(reader[columnName]);
                            }
                        }
                    }
                    con.Close();        //Although using automatically closes the connection
                }

                return values;
            }
        }
}
