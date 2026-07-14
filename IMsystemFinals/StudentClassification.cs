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
    public partial class pnlStudentClassification : UserControl
    {
        public pnlStudentClassification()
        {
            InitializeComponent();
        }

        private void btnClassOne_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.FindForm() as MainForm;

            string query = "SELECT * FROM child WHERE ClassLvl = 'Nursery'";
            string className = "- Nursery";
            var slist = new pnlStudentList(query, className);
            mainForm.LoadControl(slist);
        }

        private void btnClassTwo_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.FindForm() as MainForm;

            string query = "SELECT * FROM child WHERE ClassLvl = 'Kindergarten'";
            string className = "- Kindergarten";
            var slist = new pnlStudentList(query, className);
            mainForm.LoadControl(slist);
        }

        private void btnGraduates_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.FindForm() as MainForm;

            string query = "SELECT * FROM child WHERE ClassLvl = 'Graduates'";
            string className = "- Graduates";
            var slist = new pnlStudentList(query, className);
            mainForm.LoadControl(slist);
        }

        private void btnOthers_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.FindForm() as MainForm;

            string query = "SELECT * FROM child WHERE ClassLvl = 'Others'";
            string className = "- Others";
            var slist = new pnlStudentList(query, className);
            mainForm.LoadControl(slist);
        }
        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.FindForm() as MainForm;
            mainForm.LoadControl(new AddStudentData());
        }

        private void btnViewStudentQf_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.FindForm() as MainForm;
            ctrlViewGuardian viewGuardian = new ctrlViewGuardian();
            mainForm.LoadControl(viewGuardian);
        }
    }
}
