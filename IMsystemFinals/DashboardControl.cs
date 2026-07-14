using MySql.Data.MySqlClient;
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
    public partial class DashboardControl : UserControl
    {
        public DashboardControl()
        {
            InitializeComponent();
            DisplayDashboardStats();
        }
        public void DisplayDashboardStats()
        {
            var stats = OtherFunctions.GetDashboardStats();
            lblStudentsCount.Text = stats.TotalStudents.ToString();
            lblNurseryCount.Text = stats.NurseryStudents.ToString();
            lblKinderCount.Text = stats.KinderStudents.ToString();
            lblMonthlyTransactionCount.Text = stats.totalPayments.ToString();
            lblCurrentMonthTotalRevenue.Text = stats.totalAmountPaid.ToString("C2");
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.FindForm() as MainForm;
            mainForm.LoadControl(new AddStudentData());
        }

        private void btnCreateInvoice_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.FindForm() as MainForm;
            mainForm.LoadControl(new InvoiceControl());
        }

        private void btnViewStudentQf_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.FindForm() as MainForm;
            mainForm.LoadControl(new ctrlSearchStudent());
        }
    }
}
