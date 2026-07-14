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
    public partial class TransactionControl : UserControl
    {
        public Payment payment;
        public TransactionControl()
        {
            InitializeComponent();
            LoadRecords();
            this.AutoScroll = false; // Disable all scrolling
            this.HorizontalScroll.Enabled = false; 
            this.HorizontalScroll.Visible = false;
            this.HorizontalScroll.Maximum = 0;
            this.AutoScroll = true;
        }
        public void LoadRecords()
        {
            var transactions = Payment.RetrieveAllPayments();

            flpTransac.Controls.Clear();

            if (transactions == null || transactions.Count == 0)
            {
                lblNotice.Visible = true;
                lblNotice2.Visible = true;
            }
            else
            {
                lblNotice.Visible = false;
                lblNotice2.Visible = false;
                foreach (var transaction in transactions)
                {
                    var transactionCard = new TransactionCard(transaction);
                    flpTransac.Controls.Add(transactionCard);
                }
            }
        }
    }
}
