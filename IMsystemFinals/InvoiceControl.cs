using IMsystemFinals;
using Org.BouncyCastle.Asn1.Cmp;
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
    public partial class InvoiceControl : UserControl
    {

        public InvoiceControl()
        {
            InitializeComponent();
            clbFeeList.ItemCheck += clbFeeList_ItemCheck;
        }
        private void ClearAll()
        {
            foreach (Control control in this.Controls)
            {
                if (control is TextBox textBox)
                {
                    textBox.Clear();
                }
                else if (control is ComboBox comboBox)
                {
                    comboBox.SelectedIndex = -1;
                }
                else if (control is DateTimePicker dateTimePicker)
                {
                    dateTimePicker.Value = DateTime.Today;
                }
            }
        }

        public void UpdateBalances()
        {
            decimal overallBalance = 0m;

            foreach (var item in clbFeeList.Items)
            {
                string itemStr = item.ToString();
                int pesoIndex = itemStr.IndexOf('₱');
                int pipeIndex = itemStr.IndexOf('|');

                if (pesoIndex >= 0 && pipeIndex > pesoIndex)
                {
                    string amountStr = itemStr.Substring(pesoIndex + 1, pipeIndex - pesoIndex - 1)
                                              .Replace(",", "")
                                              .Trim();

                    if (decimal.TryParse(amountStr, out decimal amount))
                    {
                        overallBalance += amount;
                    }
                }
            }

            txtOverallBalance.Text = overallBalance.ToString("N2");

            decimal checkedTotal = 0m;

            foreach (object checkedItem in clbFeeList.CheckedItems)
            {
                string itemStr = checkedItem.ToString();
                int pesoIndex = itemStr.IndexOf('₱');
                int pipeIndex = itemStr.IndexOf('|');

                if (pesoIndex >= 0 && pipeIndex > pesoIndex)
                {
                    string amountStr = itemStr.Substring(pesoIndex + 1, pipeIndex - pesoIndex - 1)
                                              .Replace(",", "")
                                              .Trim();

                    if (decimal.TryParse(amountStr, out decimal amount))
                    {
                        checkedTotal += amount;
                    }
                }
            }

            txtAmountPaid.Text = checkedTotal.ToString("N2");

            decimal remainingBalance = overallBalance - checkedTotal;
            txtRemainingBalance.Text = remainingBalance.ToString("N2");
        }


        private void clbFeeList_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            this.BeginInvoke((MethodInvoker)delegate { UpdateBalances(); });

        }
        private void clbFeeList_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateBalances();
        }
        private void txtBilledTo_TextChanged(object sender, EventArgs e)
        {
            string searchQuery = txtBilledTo.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchQuery) || searchQuery.Length < 3)
            {
                clbStudentsList.Items.Clear();
                return;
            }

            string query = "SELECT * FROM child WHERE CONCAT(FirstName, ' ', MiddleName, ' ', LastName) LIKE @search";
            var parameters = new Dictionary<string, object>
            {
                { "@search", "%" + searchQuery + "%" }
            };

            var students = Student.RetrieveAll(query, parameters);

            clbStudentsList.Items.Clear();

            foreach (var student in students)
            {
                string studDetails = $"({student.ChildID}) {student.LastName}, {student.FirstName} - ({student.ClassLvl})";
                clbStudentsList.Items.Add(studDetails);
            }
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void btnConfirmRevision_Click(object sender, EventArgs e)
        {
            if (clbStudentsList.SelectedItem == null)
            {
                MessageBox.Show("Please select a student before confirming the revision.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedStudent = clbStudentsList.SelectedItem.ToString();
            string[] studentParts = selectedStudent.Split(')');
            if (studentParts.Length == 0)
            {
                MessageBox.Show("Invalid student selection format.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string childID = studentParts[0].Trim('(', ' ');

            string paymentID = Payment.GenerateID();

            if (string.IsNullOrWhiteSpace(txtAmountPaid?.Text))
            {
                MessageBox.Show("Amount Paid cannot be empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtAmountPaid.Text.Replace(",", ""), out decimal amountPaid))
            {
                MessageBox.Show("Invalid Amount Paid format.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Payment.ToCreatePayment(paymentID);

            foreach (var fee in clbFeeList.CheckedItems)
            {
                string feeString = fee.ToString();
                if (!feeString.Contains("[") || !feeString.Contains("]") || !feeString.Contains("|"))
                {
                    MessageBox.Show($"Invalid fee format: {feeString}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    continue;
                }

                string billID = feeString.Split('[')[1].Split(']')[0].Trim();
                string billItemNo = feeString.Substring(feeString.LastIndexOf('|') + 1).Trim();

                Payment.ToPay(paymentID, childID, billID);
                Payment.MarkItemsAsPaid(billItemNo);
            }

            Payment.ToAddAmount(amountPaid.ToString(), paymentID);
            MessageBox.Show("Payment has been successfully recorded.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Bills.PopulateCmbOnChildID(this.clbFeeList, childID);
            CheckFeeListItems();
        }

        private void chkCheckAll_CheckedChanged(object sender, EventArgs e)
        {
            bool checkAll = chkCheckAll.Checked;

            for (int i = 0; i < clbFeeList.Items.Count; i++)
            {
                clbFeeList.SetItemChecked(i, checkAll);
            }
        }
        public void DisplayStudentBillItems(CheckedListBox clbStudentsList, CheckedListBox clbFeeList)
        {
            if (clbStudentsList.SelectedItem == null) return;

            string selectedStudent = clbStudentsList.SelectedItem.ToString();
            string childID = selectedStudent.Split(')')[0].Trim('(', ' ');
            Bills.PopulateCmbOnChildID(clbFeeList, childID);
        }

        private void clbStudentsList_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplayStudentBillItems(clbStudentsList, clbFeeList);
            CheckFeeListItems();
        }

        private void CheckFeeListItems()
        {
            if (clbFeeList.Items.Count == 0)
            {
                lblNotice.Visible = true;
                chkCheckAll.Visible = false;
            }
        }
    }
}
