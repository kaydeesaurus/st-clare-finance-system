using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace IMsystemFinals
{
    public static class Database
    {
        public static string connString = "server = 127.0.0.1; username = root; password =; database = stclareschooldb;";

        public static MySqlConnection GetConnection()
        {
            try
            {
                var conn = new MySqlConnection(connString);
                conn.Open();
                Console.WriteLine("DEBUG: StackTrace -> " + Environment.StackTrace);
                return conn;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Connection error: " + ex.Message);
                return null;
            }
        }
        public static void CloseConnection(MySqlConnection conn)
        {
            if (conn != null && conn.State == System.Data.ConnectionState.Open)
            {
                conn.Close();
            }
        }
    }
}
