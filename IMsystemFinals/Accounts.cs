using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IMsystemFinals
{
    public class Accounts
    {
        public static bool AuthenticateAccount(string username, string password)
        {
            bool isAuthenticated = false;
            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    string query = "SELECT COUNT(*) FROM accounts WHERE AccName = @username AND AccPassword = @password";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        isAuthenticated = count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error authenticating account: " + ex.Message);
            }
            return isAuthenticated;
        }
        public static (string role, string uname) GetAccNameAndRole(string username)
        {
            string role = string.Empty;
            string uname = string.Empty;
            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    string query = "SELECT AccRole, AccName FROM accounts WHERE AccName = @username";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                role = reader["AccRole"] != DBNull.Value ? reader["AccRole"].ToString() : null;
                                uname = reader["AccName"] != DBNull.Value ? reader["AccName"].ToString() : null;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving account details: " + ex.Message);
            }
            return (role, uname);
        }
    }
}
