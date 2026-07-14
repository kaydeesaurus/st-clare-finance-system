using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.EdEC;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZstdSharp.Unsafe;

namespace IMsystemFinals
{
    public class Person
    {
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public static int CalculateAge(DateTime birthDate)
        {
            DateTime today = DateTime.Today;
            int age = today.Year - birthDate.Year;
            if (birthDate > today.AddYears(-age)) age--;
            return age;
        }
    }
    public class Student : Person
    {
        public string ChildID { get; set; } = string.Empty;
        public int Age { get; set; }
        public string ClassLvl { get; set; } = string.Empty; 
        public string PhysicalAddress { get; set; } = string.Empty;
        public string Birthdate { get; set; } = string.Empty;
        public string GuardianID { get; set; } = string.Empty;

        public static void CreateData(string childID, string firstName, string middleName, string lastName, int age, string classLvl, string physicalAddress, string birthdate, string guardianID)
        {
            try
            {
                using (var conn = Database.GetConnection())
                {
                    string query = "INSERT INTO child (ChildID, FirstName, MiddleName, LastName, Age, ClassLvl, PhysicalAddress, Birthdate, GuardianID) " +
                                   "VALUES (@ChildID, @FirstName, @MiddleName, @LastName, @Age, @ClassLvl, @PhysicalAddress, @Birthdate, @GuardianID)";
                    if (conn == null)
                    {
                        MessageBox.Show("Failed to connect to the database.", "Connection Error");
                        return;
                    }

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ChildID", childID);
                        cmd.Parameters.AddWithValue("@FirstName", firstName);
                        cmd.Parameters.AddWithValue("@MiddleName", middleName);
                        cmd.Parameters.AddWithValue("@LastName", lastName);
                        cmd.Parameters.AddWithValue("@Age", age);
                        cmd.Parameters.AddWithValue("@ClassLvl", classLvl);
                        cmd.Parameters.AddWithValue("@PhysicalAddress", physicalAddress);
                        cmd.Parameters.AddWithValue("@Birthdate", birthdate);
                        cmd.Parameters.AddWithValue("@GuardianID", guardianID);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Student added successfully.", "Success");
                        }
                        else
                        {
                            MessageBox.Show("Failed to add student.", "Insert Error");
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Insert error: " + ex.Message);
            }
        }
        public static List<Student> RetrieveAll(string query) // receive query 
        { 
            var students = new List<Student>();

            using (var conn = Database.GetConnection())
            {
                if (conn == null) return students;

                using (var cmd = new MySqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        students.Add(new Student
                        {
                            ChildID = reader["ChildID"]?.ToString(),
                            FirstName = reader["FirstName"]?.ToString(),
                            LastName = reader["LastName"]?.ToString(),
                            ClassLvl = reader["ClassLvl"]?.ToString()
                        });
                    }
                }
            }
            return students;
        }

        public static List<Student> RetrieveAll(string query, Dictionary<string, object> parameters) // overload version, for search student
        {
            var students = new List<Student>();
            using (var conn = Database.GetConnection())
            {
                if (conn == null) return students;
                using (var cmd = new MySqlCommand(query, conn))
                {
                    foreach (var param in parameters)
                    {
                        cmd.Parameters.AddWithValue(param.Key, param.Value);
                    }
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            students.Add(new Student
                            {
                                ChildID = reader["ChildID"]?.ToString(),
                                FirstName = reader["FirstName"]?.ToString(),
                                LastName = reader["LastName"]?.ToString(),
                                ClassLvl = reader["ClassLvl"]?.ToString()
                            });
                        }
                    }
                }
            }
            return students;
        }
        public static Student RetrieveData(string childID)
        {
            string query = "SELECT * FROM child WHERE ChildID = @ChildID";

            using (var conn = Database.GetConnection())
            {
                if (conn == null) return null;

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ChildID", childID);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Student
                            {
                                ChildID = reader["ChildID"]?.ToString(),
                                FirstName = reader["FirstName"]?.ToString(),
                                MiddleName = reader["MiddleName"]?.ToString(),
                                LastName = reader["LastName"]?.ToString(),
                                Age = reader["Age"] != DBNull.Value ? Convert.ToInt32(reader["Age"]) : 0,
                                ClassLvl = reader["ClassLvl"]?.ToString(),
                                PhysicalAddress = reader["PhysicalAddress"]?.ToString(),
                                Birthdate = reader["Birthdate"] != DBNull.Value ? Convert.ToDateTime(reader["Birthdate"]).ToString("yyyy-MM-dd") : string.Empty,
                                GuardianID = reader["GuardianID"]?.ToString()
                            };
                        }
                    }
                }
            }
            return null;
        }
        public static void UpdateData(string childID, string firstName, string middleName, string lastName, string classLevel, int age, string physicalAddress, string birthdate, string guardianID)
        {
            try
            {
                string query = "UPDATE child SET FirstName = @FirstName, MiddleName = @MiddleName, LastName = @LastName, Age = @Age, PhysicalAddress = @PhysicalAddress, Birthdate = @Birthdate, ClassLvl = @ClassLvl, GuardianID = @GuardianID WHERE ChildID = @ChildID";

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
                        cmd.Parameters.AddWithValue("@Age", age);
                        cmd.Parameters.AddWithValue("@PhysicalAddress", physicalAddress);
                        cmd.Parameters.AddWithValue("@Birthdate", birthdate);
                        cmd.Parameters.AddWithValue("@ChildID", childID);
                        cmd.Parameters.AddWithValue("@ClassLvl", classLevel);
                        cmd.Parameters.AddWithValue("@GuardianID", guardianID);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Student data updated successfully.", "Success");
                        }
                        else
                        {
                            MessageBox.Show("No student found with that ID.", "Not Found");
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Error updating student: " + ex.Message, "Database Error");
            }
        }
        public static bool DeleteData(string childID)
        {
            try
            {
                string query = "DELETE FROM child WHERE ChildID = @ChildID";

                using (var conn = Database.GetConnection())
                {
                    if (conn == null) return false;

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ChildID", childID);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Student deleted successfully.", "Success");
                            return true;
                        }
                        else
                        {
                            MessageBox.Show("No student found with that ID.", "Not Found");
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
            string year = DateTime.Now.Year.ToString();
            int lastNumber = 0;

            string query = "SELECT MAX(ChildID) FROM child WHERE ChildID LIKE @pattern";

            using (var conn = Database.GetConnection())
            {
                if (conn == null) return string.Empty;

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@pattern", year + "-%");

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

            return $"{year}-{newNumber.ToString("D4")}";
        }
        public static void PopulateLabels(ViewDataCtrl vdc, Student student)
        {
            if (student == null || vdc == null) return;

            vdc.lblFirstName.Text = student.FirstName;
            vdc.lblMiddleName.Text = student.MiddleName;
            vdc.lblLastName.Text = student.LastName;
            vdc.lblClassLevel.Text = student.ClassLvl;
            vdc.lblAgeDisplay.Text = student.Age.ToString();
            vdc.lblPhysicalAddress.Text = student.PhysicalAddress;
            vdc.lblBirthdate.Text = student.Birthdate.ToString();
            vdc.lblChildIDdisplay.Text = student.ChildID;
            vdc.lblGuardianID.Text = student.GuardianID;
        }
        public static void PopulateControls(EditDataCtrl edc, Student student)
        {
            string _guardianID = student.GuardianID;
            SearchGuardianCtrl sgc = new SearchGuardianCtrl(_guardianID);

            if (student == null || edc == null || sgc == null) return;

            edc.txtFirstName.Text = student.FirstName;
            edc.txtMiddleName.Text = student.MiddleName;
            edc.txtLastName.Text = student.LastName;
            edc.lblAgeDisplay.Text = student.Age.ToString();
            edc.cmbClassLevel.Text = student.ClassLvl;
            edc.txtPhysicalAddress.Text = student.PhysicalAddress;
            edc.dtpBirthdate.Value = DateTime.TryParse(student.Birthdate.ToString(), out DateTime parsedDate) ? parsedDate : DateTime.Now;
            edc.lblChildIDdisplay.Text = student.ChildID;
            sgc.txtSearch.Text = student.GuardianID;
        }
    }
}
