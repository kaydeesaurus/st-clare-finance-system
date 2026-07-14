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
    public partial class TransactionReceipt : UserControl
    {
        public TransactionReceipt(Payment payment)
        {
            InitializeComponent();
            GetEmployeeName();
            PopulateReceipt(payment);
            PopulateRichTextBox(payment);
        }

        public void PopulateReceipt(Payment payment)
        {
            lblPaymentNo.Text = payment.PaymentID;
            lblName.Text = payment.childName;
            lblPaymentDate.Text = payment.PaymentDate.ToString("d");
            lblAmount.Text = payment.AmountPaid.ToString("C2");
        }
        public void PopulateRichTextBox(Payment payment)
        {
            var feeNames = Payment.RetrieveAllFeeNames(payment.PaymentID);
            rtxtPaymentDetails.Clear();
            if (feeNames != null && feeNames.Count > 0)
            {
                foreach (var fee in feeNames)
                {
                    rtxtPaymentDetails.AppendText(fee + Environment.NewLine);
                }
            }
            else
            {
                rtxtPaymentDetails.AppendText("No fee details found." + Environment.NewLine);
            }
        }
        public void GetEmployeeName()
        {
            MainForm mainForm = (MainForm)Application.OpenForms["MainForm"];
            if (mainForm != null)
            {
                lblEmployeeName.Text = mainForm.lblUsername.Text;
            }
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.FindForm() as MainForm;
            TransactionControl tsc = new TransactionControl();
            mainForm.LoadControl(tsc);
        }

        private void btnMoreOptions_Click(object sender, EventArgs e)
        {
            pnlMoreOptions.Visible = !pnlMoreOptions.Visible;
        }
    }
}
