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
    public partial class ViewDataCtrl : UserControl
    {
        public string guardianID;
        public ViewDataCtrl(Student student)
        {
            InitializeComponent();
            AutoScroll = true;
            Student.PopulateLabels(this, student);
            guardianID = student.GuardianID;
            Guardian.PopulateLabelsOnVdc(this, guardianID);
        }

        private void linkCopy_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Clipboard.SetText(lblChildIDdisplay.Text);
            MessageBox.Show("ChildID copied to clipboard.", "System Message");
        }

        private void linkCopyChildName_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string AllName = lblFirstName.Text + " " + lblMiddleName.Text + " " + lblLastName.Text;
            Clipboard.SetText(AllName);
            MessageBox.Show("Student Complete Name copied to clipboard.", "System Message");
        }
 
        private void linkCopyContact_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Clipboard.SetText(lblContactNumber.Text);
            MessageBox.Show("Copied to clipboard.", "System Message");
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Clipboard.SetText(lblEmailAdd.Text);
            MessageBox.Show("Copied to clipboard.", "System Message");
        }

        private void btnMoreOptions_Click(object sender, EventArgs e)
        {
            pnlMoreOptions.Visible = !pnlMoreOptions.Visible;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            string query = "SELECT * FROM child WHERE ClassLvl = @ClassLvl";
            string className = string.Empty;

            if (lblClassLevel.Text == "Nursery")
            {
                query = query.Replace("@ClassLvl", "'Nursery'");
                className = "- Nursery";

            }
            else if (lblClassLevel.Text == "Kindergarten")
            {
                query = query.Replace("@ClassLvl", "'Kindergarten'");
                className = "- Kindergarten";
            }
            else if (lblClassLevel.Text == "Graduates")
            {
                query = query.Replace("@ClassLvl", "'Graduates'");
                className = "- Graduates";
            }
            else
            {
                query = query.Replace("@ClassLvl", "'Others'");
                className = "- Others";
            }

            MainForm mainForm = this.FindForm() as MainForm;
            pnlStudentList stl = new pnlStudentList(query, className);
            mainForm.LoadControl(stl);
        }
    }
}
