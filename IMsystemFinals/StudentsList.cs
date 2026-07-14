using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Windows.Forms;

namespace IMsystemFinals
{
    public partial class pnlStudentList : UserControl
    {
        private string _query;

        public pnlStudentList(string query, string ClassName)
        {
            InitializeComponent();
            _query = query;
            LoadStudents();
            lblClassName.Text = ClassName;
        }

        public void LoadStudents()
        {
            var students = Student.RetrieveAll(_query);

            flpStudentsData.Controls.Clear();

            if (students == null || students.Count == 0)
            {
                lblNotice.Visible = true;
                lblNotice2.Visible = true;
            }
            else
            {
                lblNotice.Visible = false;
                lblNotice2.Visible = false;
                foreach (var student in students)
                {
                    var studentCard = new StudentCard(student, null);
                    flpStudentsData.Controls.Add(studentCard);
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.FindForm() as MainForm;
            pnlStudentClassification stc = new pnlStudentClassification();
            mainForm.LoadControl(stc);
        }

        private void btnMoreOptions_Click(object sender, EventArgs e)
        {
            pnlMoreOptions.Visible = !pnlMoreOptions.Visible;
        }
    }
}
