using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IMsystemFinals
{
    public class Fee
    {
        public string FeeID { get; set; } = string.Empty;
        public string FeeName { get; set; } = string.Empty;
        public decimal Amount { get; set; } = 0.0m;
        public string BillItemNo { get; set; } = string.Empty;

        public static void CreateFee(string feeName, string amount)
        {
            List<Fee> fees = new List<Fee>();
            RetrieveAll(fees);
            if (fees.Any(f => f.FeeName.Equals(feeName, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Fee with this name already exists.");
                return;
            }
            else
            {
                string feeID = Fee.GenerateID(feeName);
                string query = "INSERT INTO fee (FeeID, FeeName, Amount) VALUES (@FeeID, @FeeName, @Amount)";
                using (MySqlConnection conn = Database.GetConnection())
                {
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@FeeID", feeID);
                        cmd.Parameters.AddWithValue("@FeeName", feeName);
                        cmd.Parameters.AddWithValue("@Amount", amount);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }
        public static void UpdateFee(string FeeID, string FeeName, string Amount)
        {
            string query = "UPDATE fee SET FeeName = @FeeName, Amount = @Amount WHERE FeeID = @FeeID";
            using (MySqlConnection conn = Database.GetConnection())
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FeeID", FeeID);
                    cmd.Parameters.AddWithValue("@FeeName", FeeName);
                    cmd.Parameters.AddWithValue("@Amount", Amount);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public static void RetrieveAll(List<Fee> fees)
        {
            string query = "SELECT * FROM fee";
            using (MySqlConnection conn = Database.GetConnection())
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Fee fee = new Fee
                            {
                                FeeID = reader["FeeID"].ToString(),
                                FeeName = reader["FeeName"].ToString(),
                                Amount = Convert.ToDecimal(reader["Amount"])
                            };
                            fees.Add(fee);
                        }
                    }
                }
            }
        }
        public static void RetrieveByFeeName(string feeName, List<Fee> fee)
        {
            string query = "SELECT * FROM fee WHERE FeeName = @FeeName";
            using (MySqlConnection conn = Database.GetConnection())
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FeeName", feeName);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Fee fees = new Fee 
                            {
                                FeeID = reader["FeeID"].ToString(),
                                FeeName = reader["FeeName"].ToString(),
                                Amount = Convert.ToDecimal(reader["Amount"])
                            };
                            fee.Add(fees);
                        }
                    }
                }
            }
        }
        public static void DeleteFee(string feeID)
        {
            string query = "DELETE FROM fee WHERE FeeID = @FeeID";
            using (MySqlConnection conn = Database.GetConnection())
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FeeID", feeID);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public static string GenerateID(string feeName)
        {
            string prefix = new string(feeName.Where(char.IsLetter).Take(4).ToArray()).ToUpper();
            int lastNumber = 0;

            string query = "SELECT MAX(FeeID) FROM fee WHERE FeeID LIKE @pattern";

            using (var conn = Database.GetConnection())
            {
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@pattern", $"{prefix}-%");

                    var result = cmd.ExecuteScalar()?.ToString();
                    if (!string.IsNullOrEmpty(result))
                    {
                        string[] parts = result.Split('-');
                        if (parts.Length == 2 && int.TryParse(parts[1], out int num))
                        {
                            lastNumber = num;
                        }
                    }
                }
            }
            int newNumber = lastNumber + 1;
            return $"{prefix}-{newNumber.ToString("D3")}";
        }
        public static void PopulateClb(CheckedListBox clbFeeList)
        {
            try
            {

                InvoiceControl ic = new InvoiceControl();
                List<Fee> fees = new List<Fee>();
                RetrieveAll(fees);
                clbFeeList.Items.Clear();
                foreach (var fee in fees)
                {
                    string feeDetails = $"[{fee.FeeID}] {fee.FeeName} - {fee.Amount:C}";
                    clbFeeList.Items.Add(feeDetails);
                    ic.UpdateBalances();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error " + ex.Message);
            }
        }
        public static void PopulateCmb(ComboBox cmbFeeList)
        {
            try
            {
                List<Fee> fees = new List<Fee>();
                RetrieveAll(fees);
                cmbFeeList.Items.Clear();
                foreach (var fee in fees)
                {
                    string feeDetails = $"{fee.FeeName}";
                    cmbFeeList.Items.Add(feeDetails);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error " + ex.Message);
            }
        }
    }
}
