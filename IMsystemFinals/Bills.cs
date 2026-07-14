using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IMsystemFinals
{
    public class Bills
    {
        public string BillItemNo { get; set; } = string.Empty;
        public static string CreateBill (string childID)
        {
            string billID = GenerateID();
            string DateToday = DateTime.Now.ToString("yyyy-MM-dd");
            string query = "INSERT INTO bills (DateIssued, BillID, childID) VALUES (@DateIssued, @billID, @childID)";
            using (MySqlConnection conn = Database.GetConnection())
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DateIssued", DateToday);
                    cmd.Parameters.AddWithValue("@billID", billID);
                    cmd.Parameters.AddWithValue("@childID", childID);
                    cmd.ExecuteNonQuery();
                    return billID;
                }
            }
        }
        public static void AddBillItem(string billID, string feeID, string amount, string fullFeeName)
        {
            string billItemID = GenerateBillItemID(billID);
            string sanitizedAmount = amount.Replace("₱", "").Replace(",", "");

            string query = "INSERT INTO bill_items (BillItemID, BillID, FeeID, BillItemName, Amount) " +
                           "VALUES (@BillItemID, @BillID, @FeeID, @BillItemName, @Amount)";

            using (MySqlConnection conn = Database.GetConnection())
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@BillItemID", billItemID);
                    cmd.Parameters.AddWithValue("@BillID", billID);
                    cmd.Parameters.AddWithValue("@FeeID", feeID);
                    cmd.Parameters.AddWithValue("@BillItemName", fullFeeName); // Newly added parameter
                    cmd.Parameters.AddWithValue("@Amount", sanitizedAmount);
                    cmd.ExecuteNonQuery();
                }
            }
        }


        public static List<Fee> RetrieveBillItemsByChildID(string childID)
        {
            List<Fee> fee = new List<Fee>();

            string query = @"SELECT bi.BillItemID, b.BillID, bi.BillItemName, bi.Amount FROM fee f
                           JOIN bill_items bi ON f.FeeID = bi.FeeID
                           JOIN bills b ON bi.BillID = b.BillID
                           WHERE b.childID = @childID AND bi.status = 'unpaid' ";

            using (MySqlConnection conn = Database.GetConnection())
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@childID", childID);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Fee fees = new Fee
                            {
                                BillItemNo = reader["BillItemID"].ToString(),
                                FeeID = reader["BillID"].ToString(),
                                FeeName = reader["BillItemName"].ToString(),
                                Amount = Convert.ToDecimal(reader["Amount"])
                            };
                            fee.Add(fees);
                        }
                    }
                }
            }

            return fee;
        }
        public static string PopulateCmbOnChildID(CheckedListBox FeeList, string childID)
        {
            try
            {
                List<Fee> fees = RetrieveBillItemsByChildID(childID);
                FeeList.Items.Clear();

                foreach (var fee in fees)
                {
                    string feeDetails = $"[{fee.FeeID}] {fee.FeeName} - {fee.Amount:C}                                                                              | {fee.BillItemNo}";
                    FeeList.Items.Add(feeDetails);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

            return null;
        }


        public static string GenerateID()
        {
            string currentYear = DateTime.Now.Year.ToString();
            string currentMonth = DateTime.Now.ToString("MMM").ToUpper();
            int lastNumber = 0;

            string query = "SELECT MAX(BillID) FROM bills WHERE BillID LIKE @pattern";

            using (var conn = Database.GetConnection())
            {
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@pattern", $"B-{currentYear}-{currentMonth}-%");

                    var result = cmd.ExecuteScalar()?.ToString();
                    if (!string.IsNullOrEmpty(result))
                    {
                        string[] parts = result.Split('-');
                        if (parts.Length >= 4 && int.TryParse(parts[3], out int num))
                        {
                            lastNumber = num;
                        }
                    }
                }
            }

            int newNumber = lastNumber + 1;
            return $"B-{currentYear}-{currentMonth}-{newNumber.ToString("D5")}";
        }
        public static string GenerateBillItemID(string billID)
        {
            int lastNumber = 0;
            string query = "SELECT MAX(BillItemID) FROM bill_items WHERE BillItemID LIKE @pattern";
            using (var conn = Database.GetConnection())
            {
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@pattern", $"{billID}~%"); // Corrected pattern to use '~' instead of '-'  
                    var result = cmd.ExecuteScalar()?.ToString();
                    if (!string.IsNullOrEmpty(result))
                    {
                        string[] parts = result.Split('~');
                        if (parts.Length >= 2 && int.TryParse(parts[1], out int num)) // Adjusted index to match corrected pattern  
                        {
                            lastNumber = num;
                        }
                    }
                }
            }
            int newNumber = lastNumber + 1;
            return $"{billID}~{newNumber.ToString("D2")}";
        }
    }
}
