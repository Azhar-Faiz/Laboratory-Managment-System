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
using Semester_Project.Presentation_Layer;
using Semester_Project.Data_Layer;

namespace Semester_Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnshow_Click(object sender, EventArgs e)
        {
            string name = tbuserid.Text;
            string password = tbpassword.Text;

            if(Connection.GetCredentials(name,password) == true)
            { 
                Semester_Project.Presentation_Layer.ADMIN f1 = new Semester_Project.Presentation_Layer.ADMIN();
                f1.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Username OR Password!", "ERROR!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbuserid.Text = "";
                tbpassword.Text = "";
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            HOME f1 = new HOME();
            f1.Show();
            this.Hide();
        }

        private void btnsignup_Click(object sender, EventArgs e)
        {
            SignUp f1 = new SignUp();
            f1.Show();
            this.Hide();
        }

        private void tbpassword_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == (Char)Keys.Enter)
            {
                string name = tbuserid.Text;
                string password = tbpassword.Text;

                if (Connection.GetCredentials(name, password) == true)
                {
                    Semester_Project.Presentation_Layer.ADMIN f1 = new Semester_Project.Presentation_Layer.ADMIN();
                    f1.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid Username OR Password!", "ERROR!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    tbuserid.Text = "";
                    tbpassword.Text = "";
                }
            }
        }
    }
}
