using ComponentFactory.Krypton.Toolkit; 
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IMsystemFinals
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void lnkAboutUs_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OtherFunctions.WaterMark();
        }

        private void linkTerms_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OtherFunctions.WaterMark();
        }

        private void btnDeco_Click(object sender, EventArgs e)
        {
            string url = "https://www.google.com";

            try
            {
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to perform action: " + ex.Message);
            }
        }

        private void lnkSubmitATicket_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string url = "https://www.google.com";

            try
            {
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to perform action: " + ex.Message);
            }
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text.Trim();

            if (!chkAgree.Checked)
            {
                MessageBox.Show("Please agree to the terms and conditions before logging in.",
                              "Notice",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Username and password cannot be empty.",
                              "Login Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
                return;
            }

            if (Accounts.AuthenticateAccount(user, pass))
            {
                (string role, string uname) = Accounts.GetAccNameAndRole(user);
                MainForm mainForm = new MainForm(role, uname);
                mainForm.ShowDialog();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password.",
                              "Login Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }

        private void btnShowPass_Click(object sender, EventArgs e)
        {
            MessageBox.Show(txtPassword.Text, "System Message, Please press ENTER immediately");
        }
    }
}
