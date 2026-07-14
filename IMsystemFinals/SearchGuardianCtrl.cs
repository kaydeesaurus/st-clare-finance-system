using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace IMsystemFinals
{
    public partial class SearchGuardianCtrl : UserControl
    {
        public SearchGuardianCtrl(string guardianID)
        {
            InitializeComponent();
        }

        public System.Windows.Forms.Label LblNotice
        {
            get { return this.lblNotice; }
            set { this.lblNotice = value; }
        }

        public System.Windows.Forms.Button BtnSearch
        {
            get { return this.btnSearch; }
            set { this.btnSearch = value; }
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            Guardian.GetNameOrGuardianID(txtSearch.Text);
            Guardian.PopulateLabelsOnSearch(this);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            Guardian.GetNameOrGuardianID(txtSearch.Text);

            string input = txtSearch.Text;
            if (string.IsNullOrEmpty(input)) return;
            else
            {
                Guardian.PopulateLabelsOnSearch(this);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            Guardian.GetNameOrGuardianID(txtSearch.Text);
            Guardian.PopulateLabelsOnSearch(this);
        }
    }
}
