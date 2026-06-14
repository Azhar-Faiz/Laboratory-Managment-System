using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Semester_Project.Data_Layer;
using Semester_Project.Presentation_Layer;

namespace Semester_Project
{
    public partial class HOME : Form
    {
        public HOME()
        {
            InitializeComponent();
        }

        private void HOME_Load(object sender, EventArgs e)
        {
            lblpatientd.Text = Convert.ToString(Connection.GetNumber("PATIENT"));
            lblmachines.Text = Convert.ToString(Connection.GetNumber("MACHINE"));
            lbltest.Text = Convert.ToString(Connection.GetNumber("TEST"));
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void guna2Button2_Click_1(object sender, EventArgs e)
        {
            Form1 f1 = new Form1();
            f1.Show();
            this.Hide();
        }

        private void btnPatientdata_Click(object sender, EventArgs e)
        {
            PATIENT_DATA f1 = new PATIENT_DATA();
            f1.Show();
            this.Hide();
        }

        private void guna2Button7_Click(object sender, EventArgs e)
        {
            TESTS f1 = new TESTS();
            f1.Show();
            this.Hide();
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            MACHINES f1 = new MACHINES();
            f1.Show();
            this.Hide();
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            HELP f1 = new HELP();
            f1.Show();
            this.Hide();
        }


    }
}
