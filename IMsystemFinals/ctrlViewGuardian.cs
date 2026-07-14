using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace IMsystemFinals
{
    public partial class ctrlViewGuardian : UserControl
    {
        public ctrlViewGuardian()
        {
            InitializeComponent();
            SwitchCondition();
            chkEnable.CheckedChanged += (s, e) => SwitchCondition();
            HideButton();
        }
        public void NavBack()
        {
            MainForm mainForm = this.FindForm() as MainForm;
            pnlStudentClassification scc = new pnlStudentClassification();
            mainForm.LoadControl(scc);
        }
        public void SwitchCondition()
        {
            bool isChecked = chkEnable.Checked;

            foreach (Control ctrl in this.Controls)
            {
                if (ctrl != txtSearch && ctrl != btnSearch && ctrl != chkEnable && ctrl != btnMoreOptions && ctrl != btnBack && ctrl != pnlMoreOptions)
                {
                    if (ctrl is TextBox || ctrl is ComboBox || ctrl is Button)
                    {
                        ctrl.Enabled = isChecked;
                    }
                }
            }
        }
        public void HideButton()
        {
            MainForm mainForm = (MainForm)Application.OpenForms["MainForm"];
            if (mainForm.lblRole.Text == "Manager")
            {
                btnDelete.Visible = false;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            Guardian.GetNameOrGuardianID(txtSearch.Text);

            string input = txtSearch.Text;
            if (string.IsNullOrEmpty(input)) return;
            else
            {
                Guardian.PopulateLabelsOnEdit(this, txtSearch.Text);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Guardian.DeleteData(lblGuardianID.Text);
        }

        private void btnConfirmRevision_Click(object sender, EventArgs e)
        {
            
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            NavBack();
        }

        private void btnMoreOptions_Click(object sender, EventArgs e)
        {
            pnlMoreOptions.Visible = !pnlMoreOptions.Visible;
        }

        private void btnConfirmRevision_Click_1(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show("Do you want to update guardian data? This action cannot be undone.", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    string firstName = txtFirstName?.Text ?? string.Empty;
                    string middleName = txtMiddleName?.Text ?? string.Empty;
                    string lastName = txtLastName?.Text ?? string.Empty;
                    string contactNumber = txtContactNumber?.Text ?? string.Empty;
                    string emailAddress = txtEmailAddress?.Text ?? string.Empty;
                    string guardianID = lblGuardianID?.Text ?? string.Empty;

                    if (string.IsNullOrWhiteSpace(guardianID))
                    {
                        MessageBox.Show("Guardian ID is missing. Cannot update data.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    Guardian.UpdateData(firstName, middleName, lastName, contactNumber, emailAddress, guardianID);
                    NavBack();
                }
                else
                {
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while updating guardian data:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
