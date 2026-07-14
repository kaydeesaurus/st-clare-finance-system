using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IMsystemFinals
{
    public partial class MainForm : Form
    {
        public MainForm(string role, string username)
        {
            InitializeComponent();
            lblRole.Text = role;
            lblUsername.Text = username;
            LoadControl(new DashboardControl());
            HideButton();
        }

        public void LoadControl (UserControl uControl)
        {
            uControl.Dock = DockStyle.Fill;
            pnlMain.Controls.Clear();
            pnlMain.Controls.Add(uControl);
            uControl.BringToFront();
            uControl.Show();
        }
        public void HideButton()
        {
            if (lblRole != null && !string.IsNullOrEmpty(lblRole.Text))
            {
                if (lblRole.Text == "Manager")
                {
                    btnIssueBill.Visible = false;
                }
            }
            else
            {
                MessageBox.Show("Role label not found or MainForm not initialized properly.");
            }
        }

        private void btnCtrlInvoice_Click(object sender, EventArgs e)
        {
            LoadControl(new InvoiceControl());
        }

        private void btnCtrlStudents_Click(object sender, EventArgs e)
        {
            LoadControl(new pnlStudentClassification());
        }

        private void btnCtrlTransactionRecords_Click_1(object sender, EventArgs e)
        {
            LoadControl(new TransactionControl());
        }

        private void btnCtrlDashboard_Click(object sender, EventArgs e)
        {
            LoadControl(new DashboardControl());
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            DialogResult response = MessageBox.Show("Do you wanna log out and close the application?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (response == DialogResult.Yes)
            {
                LoginForm form1 = new LoginForm();
                Application.Exit();
            }
        }

        private void btnIssueBill_Click(object sender, EventArgs e)
        {
            LoadControl(new IssueBillCtrl());
        }
    }
}
