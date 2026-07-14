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
    public partial class AddFee : UserControl
    {
        public AddFee()
        {
            InitializeComponent();
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            {
                foreach (Control control in this.Controls)
                {
                    if (control is TextBox textBox)
                    {
                        textBox.Clear();
                    }
                }
            }
        }

        private void btnConfirmAddition_Click(object sender, EventArgs e)
        {
            string FeeName = txtFeeName.Text.Trim();
            string FeeAmount = txtAmount.Text.Trim();

            Fee.CreateFee(FeeName, FeeAmount);
            MessageBox.Show("Fee added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
