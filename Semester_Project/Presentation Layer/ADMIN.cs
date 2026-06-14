using Semester_Project.Business_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Semester_Project.Presentation_Layer
{
    public partial class ADMIN : Form
    {
        public ADMIN()
        {
            InitializeComponent();
        }
    

        private void btntest_Click(object sender, EventArgs e)
        {
            TESTS f1 = new TESTS();
            f1.Show();
            this.Hide();
        }

        private void btnPatient_Click(object sender, EventArgs e)
        {
            ADMIN_PATIENT f1 = new ADMIN_PATIENT();
            f1.Show();
            this.Hide();
        }

        private void btnmachine_Click(object sender, EventArgs e)
        {
            MACHINES f1 = new MACHINES();
            f1.Show();
            this.Hide();
        }

        private void btnexpenditure_Click(object sender, EventArgs e)
        {
            EXPENDITURES f1 = new EXPENDITURES();
            this.Hide();
            f1.Show();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnemployee_Click(object sender, EventArgs e)
        {
            Employee f1 = new Employee();
            f1.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            HOME f1 = new HOME();
            f1.Show();
            this.Hide();
        }
    }
}
