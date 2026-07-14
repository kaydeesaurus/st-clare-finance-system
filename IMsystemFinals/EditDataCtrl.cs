using IMsystemFinals;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace IMsystemFinals
{
    public partial class EditDataCtrl : UserControl
    {
        private string _targetChildID;
        private string _guardianID;
        public EditDataCtrl(string targetChildID, Student student)
        {
            InitializeComponent();
            AutoScroll = true;
            _targetChildID = targetChildID;
            cmbClassLevel.Items.AddRange(new string[] { "Nursery", "Kindergarten", "Graduates", "Others" });
            Student.PopulateControls(this, student);
            _guardianID = student.GuardianID;
            showGuardian(_guardianID);
            HideDeleteButton();
        }
        public void HideDeleteButton()
        {
            MainForm mainForm = (MainForm)Application.OpenForms["MainForm"];
            if (mainForm.lblRole.Text == "Manager")
            {
                btnDelete.Visible = false;
            }
        }
        public void NavBack()
        {

            string query = "SELECT * FROM child WHERE ClassLvl = @ClassLvl";
            string className = string.Empty;

            if (cmbClassLevel.Text == "Nursery")
            {
                query = query.Replace("@ClassLvl", "'Nursery'");
                className = "- Nursery";

            }
            else if (cmbClassLevel.Text == "Kindergarten")
            {
                query = query.Replace("@ClassLvl", "'Kindergarten'");
                className = "- Kindergarten";
            }
            else if (cmbClassLevel.Text == "Graduates")
            {
                query = query.Replace("@ClassLvl", "'Graduates'");
                className = "- Graduates";
            }
            else
            {
                query = query.Replace("@ClassLvl", "'Others'");
                className = "- Others";
            }

            MainForm mainForm = this.FindForm() as MainForm;
            pnlStudentList stl = new pnlStudentList(query, className);
            mainForm.LoadControl(stl);
        }
        public string showGuardian(string guardianID)
        {
            var searchGuardianCtrl = new SearchGuardianCtrl(guardianID);

            searchGuardianCtrl.Dock = DockStyle.Fill;

            searchGuardianCtrl.txtSearch.Text = guardianID;

            pnlSearchGuardian.Controls.Add(searchGuardianCtrl);
            searchGuardianCtrl.BringToFront();
            searchGuardianCtrl.Show();

            string output = searchGuardianCtrl.lblGuardianID.Text.Trim(); // something wrong

            searchGuardianCtrl.lblNotice.Text = "Guardian ID: ";
            searchGuardianCtrl.btnSearch.Text = "SHOW";

            return output;
        }
        
        private void dtpBirthdate_ValueChanged(object sender, EventArgs e)
        {
            DateTime birthDate = dtpBirthdate.Value;
            int age = Person.CalculateAge(birthDate);
            lblAgeDisplay.Text = age.ToString();
        }

        private void btnMoreOptions_Click(object sender, EventArgs e)
        {
            pnlMoreOptions.Visible = !pnlMoreOptions.Visible;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            NavBack();
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Do you want to delete student data? This action cannot be undone.", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                Student.DeleteData(_targetChildID);
                NavBack();
            }
            else if (result == DialogResult.No || result == DialogResult.Cancel)
            {
                return;
            }
        }

        private void btnConfirmRevision_Click_1(object sender, EventArgs e)
        {
            if (chckAuthentication.Checked)
            {
                try
                {
                    string childID = _targetChildID;
                    string firstName = txtFirstName?.Text?.Trim() ?? string.Empty;
                    string middleName = txtMiddleName?.Text?.Trim() ?? string.Empty;
                    string lastName = txtLastName?.Text?.Trim() ?? string.Empty;
                    string classlevel = cmbClassLevel?.SelectedItem?.ToString() ?? string.Empty;
                    int age = 0;
                    if (!int.TryParse(lblAgeDisplay?.Text, out age))
                    {
                        MessageBox.Show("Invalid age value.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    string physicalAddress = txtPhysicalAddress?.Text?.Trim() ?? string.Empty;
                    string birthdate = dtpBirthdate?.Value.ToString("yyyy-MM-dd") ?? string.Empty;

                    string guardianID = string.Empty;
                    try
                    {
                        guardianID = showGuardian(_guardianID) ?? string.Empty;
                    }
                    catch
                    {
                        MessageBox.Show("Failed to retrieve guardian information.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(childID) ||
                        string.IsNullOrWhiteSpace(firstName) ||
                        string.IsNullOrWhiteSpace(lastName) ||
                        string.IsNullOrWhiteSpace(classlevel) ||
                        string.IsNullOrWhiteSpace(physicalAddress) ||
                        string.IsNullOrWhiteSpace(birthdate) ||
                        string.IsNullOrWhiteSpace(guardianID))
                    {
                        MessageBox.Show("Please fill in all required fields.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    Student.UpdateData(childID, firstName, middleName, lastName, classlevel, age, physicalAddress, birthdate, guardianID);
                    NavBack();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while updating the student data:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please check the authentication box to confirm changes.", "Authentication Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}