using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace IMsystemFinals
{
    public class Guardian : Person
    {
        public string GuardianID { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;

        public static void CreateData(string guardianID, string firstName, string MiddleName, string LastName, string emailAddress, string contactNumber)
        { 
            using (var conn = Database.GetConnection())
            {
                string query = "INSERT INTO guardian (GuardianID, FirstName, MiddleName, LastName, EmailAddress, ContactAddress) " +
                               "VALUES (@GuardianID, @FirstName, @MiddleName, @LastName, @EmailAddress, @ContactAddress)";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@GuardianID", guardianID);
                    cmd.Parameters.AddWithValue("@FirstName", firstName);
                    cmd.Parameters.AddWithValue("@MiddleName", MiddleName);
                    cmd.Parameters.AddWithValue("@LastName", LastName);
                    cmd.Parameters.AddWithValue("@EmailAddress", emailAddress);
                    cmd.Parameters.AddWithValue("@ContactAddress", contactNumber);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public static Guardian RetrieveData(string guardianID)
        {
            string query = "SELECT * FROM guardian WHERE GuardianID = @GuardianID"; 

            using (var conn = Database.GetConnection())
            {
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@GuardianID", guardianID);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Guardian
                            {
                                GuardianID = reader["GuardianID"].ToString(),
                                FirstName = reader["FirstName"].ToString(),
                                MiddleName = reader["MiddleName"].ToString(),
                                LastName = reader["LastName"].ToString(),
                                EmailAddress = reader["EmailAddress"].ToString(),
                                ContactNumber = reader["ContactAddress"].ToString()
                            };
                        }
                    }
                }
            }
            MessageBox.Show("Nothing");
            return null;
        }
        public static void UpdateData(string firstName, string middleName, string lastName, string contactNumber, string emailAddress, string guardianID)
        {
            try
            {
                string query = "UPDATE guardian SET FirstName = @FirstName, MiddleName = @MiddleName, LastName = @LastName, ContactAddress = @ContactAddress, EmailAddress = @EmailAddress, GuardianID = @GuardianID WHERE GuardianID = @GuardianID";

                using (var conn = Database.GetConnection())
                {
                    if (conn == null)
                    {
                        MessageBox.Show("Connection failed.");
                        return;
                    }

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@FirstName", firstName);
                        cmd.Parameters.AddWithValue("@MiddleName", middleName);
                        cmd.Parameters.AddWithValue("@LastName", lastName);
                        cmd.Parameters.AddWithValue("@EmailAddress", emailAddress);
                        cmd.Parameters.AddWithValue("@ContactAddress", contactNumber);
                        cmd.Parameters.AddWithValue("@GuardianID", guardianID);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Guardian data updated successfully.", "Success");
                        }
                        else
                        {
                            MessageBox.Show("No guardian identified.", "Not Found");
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Error updating guardian data: " + ex.Message, "Database Error");
            }
        }
        public static bool DeleteData(string guardianID)
        {
            try
            {
                string query = "DELETE FROM guardian WHERE GuardianID = @GuardianID";

                using (var conn = Database.GetConnection())
                {
                    if (conn == null) return false;

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@GuardianID", guardianID);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Guardian data deleted successfully.", "Success");
                            return true;
                        }
                        else
                        {
                            MessageBox.Show("No guardian identified.", "Not Found");
                            return false;
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Cannot delete record", "Error");
                Console.WriteLine("Cannot delete record, ", ex.Message);
                return false;
            }
        }
        public static string GenerateID()
        {
            int lastNumber = 0;

            string query = "SELECT MAX(GuardianID) FROM guardian WHERE GuardianID LIKE @pattern";

            using (var conn = Database.GetConnection())
            {
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@pattern", $"GRD%");
                    var result = cmd.ExecuteScalar()?.ToString();

                    if (!string.IsNullOrEmpty(result) && result.Length >= 8)
                    {
                        string numberPart = result.Substring(3);
                        if (int.TryParse(numberPart, out int num))
                        {
                            lastNumber = num;
                        }
                    }
                }
            }

            int newNumber = lastNumber + 1;
            return $"GRD{newNumber.ToString("D5")}";
        }
        public static Guardian GetNameOrGuardianID(string input)
        {
            string query = @"
            SELECT * FROM guardian 
            WHERE GuardianID = @input 
            OR LOWER(CONCAT(TRIM(FirstName), ' ', TRIM(LastName))) = LOWER(TRIM(@input))";

            using (var conn = Database.GetConnection())
            {
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@input", input);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Guardian
                            {
                                GuardianID = reader["GuardianID"].ToString(),
                                FirstName = reader["FirstName"].ToString(),
                                MiddleName = reader["MiddleName"].ToString(),
                                LastName = reader["LastName"].ToString(),
                                EmailAddress = reader["EmailAddress"].ToString(),
                                ContactNumber = reader["ContactAddress"].ToString()
                            };
                        }
                    }
                }
            }
            return null;
        }
        public static void PopulateLabelsOnVdc(ViewDataCtrl vdc, string guardianID)
        {
            if (vdc == null) return;

            Guardian guardian = RetrieveData(guardianID);
            if (guardian == null) return;

            vdc.lblGuardianNameAndRel.Text = $"{guardian.FirstName} {guardian.MiddleName} {guardian.LastName}";
            vdc.lblContactNumber.Text = guardian.ContactNumber;
            vdc.lblEmailAdd.Text = guardian.EmailAddress;
        }
        public static void PopulateLabelsOnEdit(ctrlViewGuardian cgv, string childID)
        {
            if (cgv == null) return;
            Guardian guardian = GetNameOrGuardianID(cgv.txtSearch.Text);
            if (guardian == null) return;
            cgv.lblGuardianID.Text = guardian.GuardianID;
            cgv.txtFirstName.Text = guardian.FirstName;
            cgv.txtMiddleName.Text = guardian.MiddleName;
            cgv.txtLastName.Text = guardian.LastName;
            cgv.txtEmailAddress.Text = guardian.EmailAddress;
            cgv.txtContactNumber.Text = guardian.ContactNumber;
        }
        public static void PopulateLabelsOnSearch(SearchGuardianCtrl sgc)
        {
            if (sgc == null) return;
            Guardian guardian = GetNameOrGuardianID(sgc.txtSearch.Text);
            if (guardian != null)
            {
                sgc.lblFirstName.Text = guardian.FirstName;
                sgc.lblMiddleName.Text = guardian.MiddleName;
                sgc.lblLastName.Text = guardian.LastName;
                sgc.lblGuardianID.Text = guardian.GuardianID;

                foreach (Control ctrl in sgc.Controls)
                {
                    ctrl.Visible = true;
                }
            }
            else return;
        }
    }
}
