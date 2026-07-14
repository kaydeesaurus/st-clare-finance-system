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
    public partial class StudentCard : UserControl
    {

        public Student student;
        public Guardian guardian;
        public StudentCard(Student student, Guardian guardian)
        {
            this.student = student;
            InitializeComponent();
            lblName.Text = student.LastName + ", " + student.FirstName;
            lblChildID.Text = student.ChildID;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            string targetChildID = student.ChildID;

            Student stud = Student.RetrieveData(targetChildID);
            EditDataCtrl edc = new EditDataCtrl(targetChildID, stud);
            MainForm mainForm = (MainForm)this.ParentForm;
            mainForm.LoadControl(edc);
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            string targetChildID = student.ChildID;
            Student stud = Student.RetrieveData(targetChildID);
            ViewDataCtrl vdc = new ViewDataCtrl(stud);
            MainForm mainForm = (MainForm)this.ParentForm;
            mainForm.LoadControl(vdc);
        }
    }
}
