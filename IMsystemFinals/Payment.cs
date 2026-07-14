using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IMsystemFinals
{
    public class Payment
    {
        public string PaymentID { get; set; } = string.Empty;
        public DateTime PaymentDate { get; set; }
        public decimal AmountPaid { get; set; } = 0.0m;
        public string childName { get; set; } = string.Empty;
        public string BillID { get; set; } = string.Empty;

        public static string ToCreatePayment(string paymentID)
        {
            string query = "INSERT INTO payment (PaymentID) VALUES (@PaymentID)";
            using (var conn = Database.GetConnection())
            {
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PaymentID", paymentID);
                    cmd.ExecuteNonQuery();
                }
            }
            return paymentID;
        }
        public static void ToPay(string paymentID, string childID, string billID)
        {
            string query = "UPDATE payment SET PaymentDate = @PaymentDate, childID = @childID, billID = @BillID WHERE PaymentID = @PaymentID";
            using (var conn = Database.GetConnection())
            {
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PaymentDate", DateTime.Now.Date);
                    cmd.Parameters.AddWithValue("@childID", childID);
                    cmd.Parameters.AddWithValue("@PaymentID", paymentID);
                    cmd.Parameters.AddWithValue("@BillID", billID);
                    cmd.ExecuteNonQuery();
                }
            }

        }
        public static void ToAddAmount(string AmountPaid, string PaymentID)
        {
            string query = "UPDATE payment SET AmountPaid = @AmountPaid WHERE PaymentID = @PaymentID";
            using (var conn = Database.GetConnection())
            {
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AmountPaid", AmountPaid);
                    cmd.Parameters.AddWithValue("@PaymentID", PaymentID);
                    cmd.ExecuteNonQuery();
                }
            }

        }
        public static void MarkItemsAsPaid(string BillItemNo)
        {
            string query = "UPDATE bill_items SET status = 'paid' WHERE BillItemID = @BillItemID";
            using (var conn = Database.GetConnection())
            {
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@BillItemID", BillItemNo);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public static List<Payment> RetrieveAllPayments()
        {
            string query = @"SELECT p.PaymentID, p.BillID, CONCAT(c.FirstName, ' ', c.LastName) AS ChildName, 
                       p.PaymentDate, p.AmountPaid  FROM payment p JOIN child c ON p.ChildID = c.ChildID";

            List<Payment> payments = new List<Payment>();

            using (var conn = Database.GetConnection())
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Payment pay = new Payment
                            {
                                PaymentID = reader["PaymentID"].ToString(),
                                PaymentDate = Convert.ToDateTime(reader["PaymentDate"]).Date,
                                AmountPaid = Convert.ToDecimal(reader["AmountPaid"]),
                                childName = reader["ChildName"].ToString()
                            };
                            payments.Add(pay);
                        }
                    }
                }
            }
            return payments;
        }
        public static Payment RetrievePaymentDetails(string paymentID)
        {
            string query = @"SELECT p.PaymentID, p.PaymentDate, p.AmountPaid, CONCAT(c.FirstName, ' ', c.LastName) AS ChildName
                            FROM payment p JOIN child c ON p.ChildID = c.ChildID JOIN bills b ON p.BillID = b.BillID 
                            JOIN bill_items bi ON b.BillID = bi.BillID JOIN fee f ON bi.FeeID = f.FeeID
                            WHERE bi.status = 'paid' AND PaymentID = @PaymentID";
            Payment payment = new Payment();
            using (var conn = Database.GetConnection())
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PaymentID", paymentID);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            payment.PaymentID = reader["PaymentID"].ToString();
                            payment.childName = reader["ChildName"].ToString();
                            payment.AmountPaid = Convert.ToDecimal(reader["AmountPaid"]);
                            payment.PaymentDate = Convert.ToDateTime(reader["PaymentDate"]).Date;
                        }
                        else
                        {
                            throw new Exception("Payment not found.");
                        }
                    }
                }
            }
            return payment;
        }
        public static List<string> RetrieveAllFeeNames(string paymentID)
        {
            string query = @"SELECT f.FeeName, bi.Amount FROM payment p JOIN bills b ON p.BillID = b.BillID
                            JOIN bill_items bi ON b.BillID = bi.BillID JOIN fee f ON bi.FeeID = f.FeeID
                            WHERE bi.status = 'paid' AND PaymentID = @PaymentID";
            List<string> feeNames = new List<string>();
            using (var conn = Database.GetConnection())
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PaymentID", paymentID);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string feeName = reader["FeeName"].ToString();
                            string amount = Convert.ToDecimal(reader["Amount"]).ToString("C");
                            feeNames.Add($"{feeName} - {amount}");
                        }
                    }
                }
            }
            return feeNames;
        }
        public static void DeletePayment(string paymentID)
        {
            string updateQuery = "UPDATE bill_items SET status = 'unpaid' WHERE BillID IN (SELECT BillID FROM payment WHERE PaymentID = @PaymentID)";
            string deleteQuery = "DELETE FROM payment WHERE PaymentID = @PaymentID";

            using (var conn = Database.GetConnection())
            {
                using (var updateCmd = new MySqlCommand(updateQuery, conn))
                {
                    updateCmd.Parameters.AddWithValue("@PaymentID", paymentID);
                    updateCmd.ExecuteNonQuery();
                }
                using (var deleteCmd = new MySqlCommand(deleteQuery, conn))
                {
                    deleteCmd.Parameters.AddWithValue("@PaymentID", paymentID);
                    deleteCmd.ExecuteNonQuery();
                }
            }
        }
        public static string GenerateID()
        {
            string dateToday = DateTime.Now.ToString("yyyy-MM-dd");
            int lastNumber = 0;

            string query = "SELECT MAX(PaymentID) FROM payment WHERE PaymentID LIKE @pattern";

            using (var conn = Database.GetConnection())
            {
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@pattern", $"P-{dateToday}-%");

                    var result = cmd.ExecuteScalar()?.ToString();
                    if (!string.IsNullOrEmpty(result))
                    {
                        string[] parts = result.Split('-');
                        if (parts.Length >= 3 && int.TryParse(parts[parts.Length - 1], out int num))
                        {
                            lastNumber = num;
                        }
                    }
                }
            }
            int newNumber = lastNumber + 1;
            return $"P-{dateToday}-{newNumber.ToString("D2")}";
        }
    }
}
