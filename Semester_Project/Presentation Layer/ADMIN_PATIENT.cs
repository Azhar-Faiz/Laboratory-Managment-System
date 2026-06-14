using Semester_Project.Data_Layer;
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
    public partial class ADMIN_PATIENT : Form
    {
        public ADMIN_PATIENT()
        {
            InitializeComponent();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tbnum_TextChanged(object sender, EventArgs e)
        {
            try
            {
                int num = int.Parse(tbnum.Text);
                if(num >= 1 && num <= 12)
                {
                    dataGridView1.DataSource = Connection.GetMonthltPatient(num);
                }
                else
                {
                    MessageBox.Show("1 ---> 12", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch(FormatException)
            {
                MessageBox.Show("Enter Integer", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            try
            {
                int num = int.Parse(tbnum.Text);
                if (num >= 1 && num <= 12)
                {
                    DialogResult result = MessageBox.Show("Do you want to Delete Monthly Record!", "WARNING", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if(result == DialogResult.Yes)
                    {
                        Connection.DelMonthlyPatient(num);
                        MessageBox.Show("Monthly Record Deleted!", "DELETE", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        ADMIN_PATIENT f1 = new ADMIN_PATIENT();
                        f1.Show();
                        this.Hide();
                    }
                }
                else
                {
                    MessageBox.Show("1 ---> 12", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Enter Integer", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btntruncate_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Do you want to Delete all Patient Record!", "WARNING", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if(result == DialogResult.Yes)
            {
                Connection.TruncatePatient();
                MessageBox.Show("All Patient Record Deleted!", "DELETE", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ADMIN_PATIENT f1 = new ADMIN_PATIENT();
                f1.Show();
                this.Hide();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ADMIN f1 = new ADMIN();
            f1.Show();
            this.Hide();
        }
    }
}
