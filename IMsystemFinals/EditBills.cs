using IMsystemFinals;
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
    public partial class EditBills : UserControl
    {
        public EditBills(string billNo, Fees fees)
        {
            InitializeComponent();
            cmbPaymentMethod.Items.AddRange(new string[] { "Cash", "Mobile Payment (GCash)", "Mobile Payment (Maya)" });
            Fees.PopulateControls(this, fees);
        }
        private void NavBack()
        {
            MainForm mainForm = this.FindForm() as MainForm;
            TransactionControl trc = new TransactionControl();
            mainForm.LoadControl(trc);
        }
        private void btnMoreOptions_Click(object sender, EventArgs e)
        {
            pnlMoreOptions.Visible = !pnlMoreOptions.Visible;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            NavBack();
        }

        private void btnConfirmRevision_Click(object sender, EventArgs e)
        {
            if (txtAmount != null && int.TryParse(txtAmount.Text, out int amount))
            {
                string BillNo = lblBillNo != null ? lblBillNo.Text : string.Empty;
                string paymentDate = dtpPaymentDate != null ? dtpPaymentDate.Value.ToString("yyyy-MM-dd") : string.Empty;
                string feeDescription = txtFeeDesc != null ? txtFeeDesc.Text : string.Empty;
                string paymentMethod = cmbPaymentMethod != null ? cmbPaymentMethod.Text : string.Empty;

                if (string.IsNullOrEmpty(BillNo) || string.IsNullOrEmpty(paymentDate) || string.IsNullOrEmpty(feeDescription) || string.IsNullOrEmpty(paymentMethod))
                {
                    MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                try
                {
                    Fees.UpdateRecord(BillNo, paymentDate, amount, feeDescription, paymentMethod);
                    NavBack();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while updating the record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid numeric value for the amount.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}