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
    public partial class IssueBillCtrl : UserControl
    {
        //private int originalClbHeight;
        //private bool isClbExpanded = false;
        public IssueBillCtrl()
        {
            InitializeComponent();
            Fee.PopulateClb(this.clbFeeList);
            cmbClassLevel.Items.AddRange(new string[] { "Nursery", "Kindergarten", "Graduates", "Others" });
            //originalClbHeight = clbStudentsList.Height;
            //cmbClassLevel.SelectedIndex = cmbClassLevel.Items.Count > 0 ? 0 : -1;
        }
        //private void ToggleCheckedListBox()
        //{
        //    if (!isClbExpanded)
        //    {
        //        clbStudentsList.Height += 100; 
        //        btnToggle.Text = "▲";         
        //        isClbExpanded = true;
        //    }
        //    else
        //    {
        //        clbStudentsList.Height = originalClbHeight; 
        //        btnToggle.Text = "▼";                   
        //        isClbExpanded = false;
        //    }
        //}

        public void LoadStudentsByClassLevel(ComboBox cmbClassLevel, CheckedListBox clbStudentsList)
        {
            string selectedLevel = cmbClassLevel.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(selectedLevel)) return;

            string query = "SELECT * FROM child WHERE ClassLvl = @classLvl";
            var parameters = new Dictionary<string, object>
            {
                { "@classLvl", selectedLevel }
            };

            var students = Student.RetrieveAll(query, parameters);

            clbStudentsList.Items.Clear();

            foreach (var student in students)
            {
                string studDetails = $"({student.ChildID}) {student.LastName}, {student.FirstName} ({student.ClassLvl})";
                clbStudentsList.Items.Add(studDetails);
            }
        }

        
        private void btnUncheckAll_Click(object sender, EventArgs e)
        {
            foreach (Control control in this.Controls)
            {
                if (control is CheckBox checkBox)
                {
                    checkBox.Checked = false;
                }
                else if (control is CheckedListBox checkedListBox)
                {
                    for (int i = 0; i < checkedListBox.Items.Count; i++)
                    {
                        checkedListBox.SetItemChecked(i, false);
                    }
                }
            }
        }

        private void txtSearchName_TextChanged(object sender, EventArgs e)
        {
            cmbClassLevel.SelectedIndex = -1;
            string searchQuery = txtSearchName.Text.Trim();
 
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
        
        private void btnAddFee_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.FindForm() as MainForm;
            AddFee adf = new AddFee();
            mainForm.LoadControl(adf);
        }

        private void btnMoreOptions_Click(object sender, EventArgs e)
        {
            pnlMoreOptions.Visible = !pnlMoreOptions.Visible;
        }

        private void cmbClassLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadStudentsByClassLevel(cmbClassLevel, clbStudentsList);
            txtSearchName.Clear();
        }

        private void btnConfirmBilling_Click(object sender, EventArgs e)
        {
            foreach (var student in clbStudentsList.CheckedItems)
            {
                try
                {
                    string studentDetails = student?.ToString();
                    if (string.IsNullOrWhiteSpace(studentDetails)) continue;

                    string[] studentParts = studentDetails.Split(')');
                    if (studentParts.Length < 1) continue;

                    string childID = studentParts[0].Trim('(', ' ');
                    if (string.IsNullOrWhiteSpace(childID)) continue;

                    string billID = Bills.CreateBill(childID);
                    if (string.IsNullOrWhiteSpace(billID)) continue;

                    foreach (var fees in clbFeeList.CheckedItems)
                    {
                        try
                        {
                            string feeDetails = fees?.ToString();
                            if (string.IsNullOrWhiteSpace(feeDetails)) continue;

                            string[] feeParts = feeDetails.Split(' ');
                            if (feeParts.Length < 1) continue;

                            string feeID = feeParts[0].Trim('[', ']');
                            if (string.IsNullOrWhiteSpace(feeID)) continue;

                            int startIndex = feeDetails.IndexOf(']') + 1;
                            int endIndex = feeDetails.LastIndexOf('-');
                            string feeName = (startIndex > 0 && endIndex > startIndex)
                                ? feeDetails.Substring(startIndex, endIndex - startIndex).Trim()
                                : "";

                            string amount = feeDetails.Contains("₱")
                                ? feeDetails.Substring(feeDetails.IndexOf('₱') + 1).Trim()
                                : "";

                            Bills.AddBillItem(billID, feeID, amount, feeName);


                            //// Generate 10 months of bills starting from current month
                            //DateTime currentMonth = DateTime.Now;
                            //for (int i = 0; i < 10; i++)
                            //{
                            //    DateTime targetMonth = currentMonth.AddMonths(i);
                            //    string monthName = targetMonth.ToString("MMMM");

                            //    string fullFeeName = $"{feeNameBase} ({monthName})"; //move out without the month

                            //    // Optionally: Add month suffix to feeID (if needed)
                            //    // string feeIDWithMonth = $"{feeID}-{monthName}";

                            //     // move out
                            //}
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error processing fee: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    MessageBox.Show("Billed successfully");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error processing student: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnEditFee_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.FindForm() as MainForm;
            EditFee edf = new EditFee();
            mainForm.LoadControl(edf);
        }

        private void chkCheckAllStuds_CheckedChanged(object sender, EventArgs e)
        {
            bool checkAll = chkCheckAllStuds.Checked;

            for (int i = 0; i < clbStudentsList.Items.Count; i++)
            {
                clbStudentsList.SetItemChecked(i, checkAll);
            }
        }

        private void chkCheckAllFeeTypes_CheckedChanged(object sender, EventArgs e)
        {
            bool checkAll = chkCheckAllFeeTypes.Checked;

            for (int i = 0; i < clbFeeList.Items.Count; i++)
            {
                clbFeeList.SetItemChecked(i, checkAll);
            }
        }

        private void btnToggle_Click(object sender, EventArgs e)
        {
            //ToggleCheckedListBox();
        }

        private void UpdateBalances()
        {
            decimal totalAmount = 0;
            int feeCount = 0;

            foreach (var fee in clbFeeList.CheckedItems)
            {
                string feeDetails = fee.ToString();
                if (feeDetails.Contains("₱"))
                {
                    string amountStr = feeDetails.Substring(feeDetails.IndexOf('₱') + 1).Trim();
                    if (decimal.TryParse(amountStr, out decimal amount))
                    {
                        totalAmount += amount;
                        feeCount++;
                    }
                }
            }
            txtTotalAmount.Text = totalAmount.ToString("C"); 
            txtFeeCount.Text = feeCount.ToString();
            txtMonthlyBilling.Text = DateTime.Now.ToString("MMMM yyyy");
        }

        private void clbFeeList_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateBalances();
        }

        private void clbFeeList_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            this.BeginInvoke((MethodInvoker)delegate { UpdateBalances(); });
        }
    }
}
