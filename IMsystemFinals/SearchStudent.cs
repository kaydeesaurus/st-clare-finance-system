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
    public partial class ctrlSearchStudent : UserControl
    {
        public ctrlSearchStudent()
        {
            InitializeComponent();
        }
        private void ToPopUp()
        {
            string searchQuery = txtSearch.Text.Trim();
            string query = "SELECT * FROM child WHERE CONCAT(FirstName, ' ', MiddleName, ' ', LastName) LIKE @search";
            var parameters = new Dictionary<string, object>
            {
                { "@search", "%" + searchQuery + "%" }
            };

            var students = Student.RetrieveAll(query, parameters);

            flpStudents.Controls.Clear();

            foreach (var student in students)
            {
                var studentCard = new StudentCard(student, null);
                flpStudents.Controls.Add(studentCard);
            }
        }
        public void NavBack()
        {
            MainForm mainForm = this.FindForm() as MainForm;
            DashboardControl dbc = new DashboardControl();
            mainForm.LoadControl(dbc);
        }
        private void btnMoreOptions_Click(object sender, EventArgs e)
        {
            pnlMoreOptions.Visible = !pnlMoreOptions.Visible;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ToPopUp();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ToPopUp();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            NavBack();
        }
    }
}
