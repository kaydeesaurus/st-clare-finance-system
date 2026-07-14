using Org.BouncyCastle.Crmf;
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
    public partial class TransactionCard : UserControl
    {
        private Payment payment;
        public TransactionCard(Payment payment)
        {
            InitializeComponent();
            this.payment = payment;
            lblPaymentNo.Text = payment.PaymentID;
            lblOverallAmount.Text = payment.AmountPaid.ToString("C2");
            lblPaymentDate.Text = payment.PaymentDate.ToString("d"); 
            lblChildName.Text = payment.childName.ToString();
            HideButton();
        }


        public void HideButton()
        {
            MainForm mainForm = (MainForm)Application.OpenForms["MainForm"];
            if (mainForm.lblRole.Text == "Manager")
            {
                btnDelete.Visible = false;
            }
        }
        private void btnView_Click(object sender, EventArgs e)
        {
            string PaymentNo = this.payment.PaymentID;
            Payment paymentDetails = Payment.RetrievePaymentDetails(PaymentNo);
            TransactionReceipt trc = new TransactionReceipt(paymentDetails);
            MainForm mainForm = (MainForm)this.ParentForm;
            mainForm.LoadControl(trc);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("Do you want to delete transaction record? This action cannot be undone.", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                string paymentID = this.payment.PaymentID;

                Payment.DeletePayment(paymentID);
                MainForm mainForm = (MainForm)Application.OpenForms["MainForm"];
                mainForm.LoadControl(new TransactionControl());
            }
            else if (result == DialogResult.No || result == DialogResult.Cancel)
            {
                return;
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {

            string billNo = string.Empty;
            Fees fee = Fees.RetrieveARecord(billNo);
            MainForm mainForm = (MainForm)Application.OpenForms["MainForm"];
            mainForm.LoadControl(new EditBills(billNo, fee));
        }
    }
}
