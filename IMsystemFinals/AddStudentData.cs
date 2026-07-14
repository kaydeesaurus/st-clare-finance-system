using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IMsystemFinals
{
    public partial class AddStudentData : UserControl
    {
        public AddStudentData()
        {
            InitializeComponent();
            AutoScroll = true;
            cmbClassLvl.Items.AddRange(new string[] { "Nursery", "Kindergarten" });
            SwitchCondition();
            chckAssociate.CheckedChanged += (s, e) => SwitchCondition();
        }
        private void ClearAllControls()
        {
            foreach (Control control in this.Controls)
            {
                if (control is TextBox textBox)
                {
                    textBox.Clear();
                }
                else if (control is ComboBox comboBox)
                {
                    comboBox.SelectedIndex = -1;
                }
                else if (control is DateTimePicker dateTimePicker)
                {
                    dateTimePicker.Value = DateTime.Now;
                }
                else
                {
                    ClearAllControlsRecursive(control);
                }
            }
        }

        private void ClearAllControlsRecursive(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is TextBox textBox)
                {
                    textBox.Clear();
                }
                else if (control is ComboBox comboBox)
                {
                    comboBox.SelectedIndex = -1;
                }
                else if (control is DateTimePicker dateTimePicker)
                {
                    dateTimePicker.Value = DateTime.Now;
                }
                else if (control.HasChildren)
                {
                    ClearAllControlsRecursive(control);
                }
            }
        }

        private void dtpBirthdate_ValueChanged(object sender, EventArgs e)
        {
            DateTime birthDate = dtpBirthdate.Value;
            int age = Person.CalculateAge(birthDate);
            txtAge.Text = age.ToString();
        }

        private void SwitchCondition()
        {
            pnlSetting.Controls.Clear();
            if (chckAssociate.Checked)
            {
                var searchGuardianCtrl = new SearchGuardianCtrl(null);
                searchGuardianCtrl.Dock = DockStyle.Fill;
                pnlSetting.Controls.Add(searchGuardianCtrl);
                searchGuardianCtrl.BringToFront();
                searchGuardianCtrl.Show();
            }
            else
            {
                var addGuardianCtrl = new AddGuardianCtrl();
                addGuardianCtrl.Dock = DockStyle.Fill;
                pnlSetting.Controls.Add(addGuardianCtrl);
                addGuardianCtrl.BringToFront();
                addGuardianCtrl.Show();
            }
        
        }

        private void btnMoreOptions_Click(object sender, EventArgs e)
        {
            pnlMoreOptions.Visible = !pnlMoreOptions.Visible;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.FindForm() as MainForm;
            pnlStudentClassification stc = new pnlStudentClassification();
            mainForm.LoadControl(stc);
        }

        private void btnConfirmAddition_Click(object sender, EventArgs e)
        {
            try
            {
                if (!chckAssociate.Checked)
                {
                    AddGuardianCtrl agc = pnlSetting.Controls.OfType<AddGuardianCtrl>().FirstOrDefault();
                    if (agc != null)
                    {
                        string guardianID = Guardian.GenerateID();
                        string gFirstName = agc.txtFirstName.Text.Trim();
                        string gMiddleName = agc.txtMiddleName.Text.Trim();
                        string gLastName = agc.txtLastName.Text.Trim();
                        string emailAddress = agc.txtEmailAddress.Text.Trim();
                        string contactNumber = agc.txtContactNumber.Text.Trim();

                        Guardian.CreateData(guardianID, gFirstName, gMiddleName, gLastName, emailAddress, contactNumber);

                        string childID = Student.GenerateID();
                        string firstName = txtFirstName.Text.Trim();
                        string middleName = txtMiddleName.Text.Trim();
                        string lastName = txtLastName.Text.Trim();
                        int age;

                        if (!int.TryParse(txtAge.Text, out age))
                        {
                            MessageBox.Show("Invalid age value.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        string classLvl = cmbClassLvl.SelectedItem?.ToString();
                        if (string.IsNullOrEmpty(classLvl))
                        {
                            MessageBox.Show("Please select a class level.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        string physicalAddress = txtPhysicalAddress.Text.Trim();
                        string birthdate = dtpBirthdate.Value.ToString("yyyy-MM-dd");

                        Student.CreateData(childID, firstName, middleName, lastName, age, classLvl, physicalAddress, birthdate, guardianID);
                        ClearAllControls();
                    }
                    else
                    {
                        MessageBox.Show("Guardian information is missing.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else if (chckAssociate.Checked)
                {
                    SearchGuardianCtrl sgc = pnlSetting.Controls.OfType<SearchGuardianCtrl>().FirstOrDefault();
                    if (sgc == null)
                    {
                        MessageBox.Show("Search Guardian control not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    Guardian guardian = Guardian.GetNameOrGuardianID(sgc.txtSearch.Text.Trim());
                    if (guardian == null)
                    {
                        MessageBox.Show("Guardian not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    string guardianID = guardian.GuardianID;

                    string childID = Student.GenerateID();
                    string firstName = txtFirstName.Text.Trim();
                    string middleName = txtMiddleName.Text.Trim();
                    string lastName = txtLastName.Text.Trim();
                    int age;
                    if (!int.TryParse(txtAge.Text, out age))
                    {
                        MessageBox.Show("Invalid age value.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    string classLvl = cmbClassLvl.SelectedItem?.ToString();
                    if (string.IsNullOrEmpty(classLvl))
                    {
                        MessageBox.Show("Please select a class level.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    string physicalAddress = txtPhysicalAddress.Text.Trim();
                    string birthdate = dtpBirthdate.Value.ToString("yyyy-MM-dd");

                    Student.CreateData(childID, firstName, middleName, lastName, age, classLvl, physicalAddress, birthdate, guardianID);
                    ClearAllControls();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            ClearAllControls();
        }
    }
}
