using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IMsystemFinals
{
    public class OtherFunctions
    {
        public static void WaterMark()
        {
            MessageBox.Show("Final Culminating Activity - Mini CRUD-Based System:\n" +
                            "Proposed Billing System for Saint Clare Child Development Center, Burauen Leyte Inc.\n\n" +
                            "Submitted by:\n" +
                            "Sevillano, Karl Wrinkler D.\n" +
                            "Lacaba, Genesis A.\n" +
                            "Lauron, Patricia Lynn P.\n" +
                            "Maraya, Rheigne\n\n" +
                            "Submitted to:\n" +
                            "Prof. Sarah Jane Cabral\n" +
                            "Course Instructor\n", "Final Culminating Activity", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        public static (int TotalStudents, int NurseryStudents, int KinderStudents, int totalPayments, decimal totalAmountPaid) GetDashboardStats()
        {
            int totalStudents = 0;
            int nurseryStudents = 0;
            int kinderStudents = 0;
            int totalPayments = 0;
            decimal totalAmountPaid = 0;

            using (MySqlConnection conn = Database.GetConnection())
            {
                using (MySqlCommand cmd = new MySqlCommand("SELECT COUNT(*) FROM child WHERE ClassLvl != 'Others' AND ClassLvl != 'Graduates'", conn))
                {
                    totalStudents = Convert.ToInt32(cmd.ExecuteScalar());
                }

                using (MySqlCommand cmd = new MySqlCommand("SELECT COUNT(*) FROM child WHERE ClassLvl = 'Nursery'", conn))
                {
                    nurseryStudents = Convert.ToInt32(cmd.ExecuteScalar());
                }

                using (MySqlCommand cmd = new MySqlCommand("SELECT COUNT(*) FROM child WHERE ClassLvl = 'Kindergarten'", conn))
                {
                    kinderStudents = Convert.ToInt32(cmd.ExecuteScalar());
                }

                using (MySqlCommand cmd = new MySqlCommand("SELECT COUNT(*) FROM payment WHERE MONTH(PaymentDate) = MONTH(CURRENT_DATE()) AND YEAR(PaymentDate) = YEAR(CURRENT_DATE())", conn))
                {
                    totalPayments = Convert.ToInt32(cmd.ExecuteScalar());
                }

                using (MySqlCommand cmd = new MySqlCommand("SELECT SUM(AmountPaid) FROM payment WHERE MONTH(PaymentDate) = MONTH(CURRENT_DATE()) AND YEAR(PaymentDate) = YEAR(CURRENT_DATE())", conn))
                {
                    object result = cmd.ExecuteScalar();
                    totalAmountPaid = result != DBNull.Value ? Convert.ToDecimal(result) : 0;
                }
            }

            return (totalStudents, nurseryStudents, kinderStudents, totalPayments, totalAmountPaid);
        }
        public static void ShowClassLvl()
        {
            using (MySqlConnection conn = Database.GetConnection())
            {
                try
                {
                    string query = "SELECT ClassLvl FROM classlvl";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string classLvl = reader["ClassLvl"] != DBNull.Value ? reader["ClassLvl"].ToString() : null;
                                if (!string.IsNullOrEmpty(classLvl))
                                {
                                    Console.WriteLine(classLvl);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error fetching class levels: " + ex.Message);
                }
            }
        }
    }
}
