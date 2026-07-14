using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IMsystemFinals
{
    // CHANGE TO PAYMENT
    // NEEDS TO BE REWORKED
    public class Fees
    {
        public string ChildID { get; set; }
        public string BillNo { get; set; }
        public string PaymentDate { get; set; }
        public int Amount { get; set; }
        public string FeeDescription { get; set; }
        public string PaymentMethod { get; set; }
        public static void CreateRecord(string billNo, string ChildID, string paymentDate, int amount, string feeDescription, string paymentMethod)
        { 
            string query = "INSERT INTO fees (BillNo, ChildID, PaymentDate, Amount, FeeDescription, PaymentMethod)" + 
                "VALUES (@BillNo, @ChildID, @PaymentDate, @Amount, @FeeDescription, @PaymentMethod)";
            try
            {
                using (var conn = Database.GetConnection())
                {
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@BillNo", billNo);
                        cmd.Parameters.AddWithValue("@ChildID", ChildID);
                        cmd.Parameters.AddWithValue("@PaymentDate", paymentDate);
                        cmd.Parameters.AddWithValue("@Amount", amount);
                        cmd.Parameters.AddWithValue("@FeeDescription", feeDescription);
                        cmd.Parameters.AddWithValue("@PaymentMethod", paymentMethod);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                           MessageBox.Show("Record inserted successfully.");
                        }
                        else
                        {
                            MessageBox.Show("Failed to insert record.");
                        }
                    }
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show("Error: " + ex.Message);
            }   
        }
        public static List<Fees> RetrieveAllRecords()
        {
            var transactions = new List<Fees>();
            string query = "SELECT * FROM fees";
            using (var conn = Database.GetConnection())
            {
                using (var cmd = new MySqlCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            transactions.Add(new Fees
                            {
                                BillNo = reader["BillNo"].ToString(),
                                PaymentDate = reader["PaymentDate"] != DBNull.Value ? Convert.ToDateTime(reader["PaymentDate"]).ToString("yyyy-MM-dd") : string.Empty,
                                Amount = Convert.ToInt32(reader["Amount"])
                            });
                        }
                    }
                }
            }
            return transactions;
        }
        public static Fees RetrieveARecord(string BillNo)
        {
            string query = "SELECT * FROM fees WHERE BillNo = @BillNo";
            using (var conn = Database.GetConnection())
            {
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@BillNo", BillNo); // Example BillNo
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Fees
                            {
                            ChildID = reader["ChildID"].ToString(),
                            BillNo = reader["BillNo"].ToString(),
                            PaymentDate = reader["PaymentDate"] != DBNull.Value ? Convert.ToDateTime(reader["PaymentDate"]).ToString("yyyy-MM-dd") : string.Empty,
                            Amount = Convert.ToInt32(reader["Amount"]),
                            FeeDescription = reader["FeeDescription"].ToString(),
                            PaymentMethod = reader["PaymentMethod"].ToString(),
                            };
                        }
                    }
                }
            }
            return null;
        }
        public static void UpdateRecord(string BillNo, string paymentDate, int amount, string feeDescription, string paymentMethod)
        {
            string query = "UPDATE fees SET PaymentDate = @PaymentDate, Amount = @Amount, FeeDescription = @FeeDescription, PaymentMethod = @PaymentMethod WHERE BillNo = @BillNo";
            try
            {
                using (var conn = Database.GetConnection())
                {
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@PaymentDate", paymentDate);
                        cmd.Parameters.AddWithValue("@Amount", amount);
                        cmd.Parameters.AddWithValue("@FeeDescription", feeDescription);
                        cmd.Parameters.AddWithValue("@PaymentMethod", paymentMethod);
                        cmd.Parameters.AddWithValue("@BillNo", BillNo);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Record updated successfully.");
                        }
                        else
                        {
                            MessageBox.Show("No record found to update.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating record: " + ex.Message);
            }
        }
        public static bool DeleteRecord(string BillNo)
        { 
            string query = "DELETE FROM fees WHERE BillNo = @BillNo";

            try
            {
                using (var conn = Database.GetConnection())
                {
                    if (conn == null) return false;

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@BillNo", BillNo);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Transaction deleted successfully.", "Success");
                            return true;
                        }
                        else
                        {
                            MessageBox.Show("Cannot delete.", "Not Found");
                            return false;
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Error deleting record: " + ex.Message, "Database Error");
                return false;
            }
        }
        public static string GenerateID()
        {
            string dateToday = DateTime.Now.ToString("yyyy-MM-dd");
            int lastNumber = 0;

            string query = "SELECT MAX(BillNo) FROM fees WHERE BillNo LIKE @pattern";

            using (var conn = Database.GetConnection())
            {
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@pattern", $"B-{dateToday}-%");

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
            return $"B-{dateToday}-{newNumber.ToString("D3")}";
        }
        public static void PopulateLabels(TransactionReceipt trc, Fees fees)
        {
            if (fees == null || trc == null) return;
            string nameOfChild = GetChildNameFromFee(fees.BillNo);

            trc.lblPaymentDate.Text = fees.PaymentDate;
            trc.lblName.Text = nameOfChild;
            trc.lblAmount.Text = "Php" + fees.Amount.ToString();
            trc.lblPaymentNo.Text = fees.BillNo;
        }
        public static void PopulateControls(EditBills ebc, Fees fees)
        {
            if (fees == null || ebc == null) return;
            ebc.lblChildIDdisplay.Text = fees.ChildID;
            ebc.lblBillNo.Text = fees.BillNo;
            ebc.txtAmount.Text = fees.Amount.ToString();
            ebc.txtFeeDesc.Text = fees.FeeDescription;
            ebc.cmbPaymentMethod.Text = fees.PaymentMethod;
            ebc.dtpPaymentDate.Value = DateTime.TryParse(fees.PaymentDate, out DateTime dt) ? dt : DateTime.Now;
        }
        public static string GetChildNameFromFee (string BillNo)
        {
            string query = "SELECT c.FirstName, c.LastName FROM fees f JOIN child c ON f.ChildID = c.ChildID WHERE f.BillNo = @BillNo";
            using (var conn = Database.GetConnection())
            {
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@BillNo", BillNo);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string firstName = reader["FirstName"].ToString();
                            string lastName = reader["LastName"].ToString();
                            string fullName = $"{firstName} {lastName}";
                            return fullName;
                        }
                        else
                        {
                            MessageBox.Show("No record found for the given Bill No.");
                            return null;
                        }
                    }
                }
            }
        }

    }
}
