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
    public partial class EditFee : UserControl
    {
        public EditFee()
        {
            InitializeComponent();
            Fee.PopulateCmb(this.cmbFeeNames);
        }

        private void cmbFeeNames_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cmbFeeNames.SelectedItem != null)
            {
                string selectedFee = cmbFeeNames.SelectedItem.ToString();
                List<Fee> fees = new List<Fee>();
                Fee.RetrieveAll(fees);
                Fee fee = fees.FirstOrDefault(f => f.FeeName == selectedFee);
                if (fee != null)
                {
                    lblFeeID.Text = fee.FeeID;
                    txtAmount.Text = fee.Amount.ToString("F2");
                }
            }
        }

        private void btnConfirmRevision_Click(object sender, EventArgs e)
        {
            string feeID = lblFeeID.Text;
            string feeName = cmbFeeNames.SelectedItem?.ToString();
            string amountText = txtAmount.Text;
            Fee.UpdateFee(feeID, feeName, amountText);
            MessageBox.Show("Fee updated successfully.");
        }

        private void btnMoreOptions_Click(object sender, EventArgs e)
        {
            pnlMoreOptions.Visible = !pnlMoreOptions.Visible;
        }

        private void btnDeleteFee_Click(object sender, EventArgs e)
        {
            DialogResult response = MessageBox.Show("Do you wanna delete this Fee?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (response == DialogResult.Yes)
            {
                Fee.DeleteFee(lblFeeID.Text);
            }
        }
    }
}
