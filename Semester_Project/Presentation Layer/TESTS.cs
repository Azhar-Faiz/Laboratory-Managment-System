using System;
using System.Data.Sql;
using System.Data.SqlClient;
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
using Semester_Project.Business_Layer;

namespace Semester_Project
{
    public partial class TESTS : Form
    {
        public TESTS()
        {
            InitializeComponent();
        }

        private void UPDATE()
        {
            try
            {
                string name = cbname.Text;
                int price = int.Parse(tbprice.Text);

                TEST t1 = new TEST(name, price);
                Connection.UpdateTestRecord(t1);

                TESTS f1 = new TESTS();
                f1.Show();
                this.Hide();
            }
            catch (FormatException)
            {
                MessageBox.Show("Select Name", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnhome_Click(object sender, EventArgs e)
        {
            HOME f1 = new HOME();
            f1.Show();
            this.Hide();
        }

        private void ADD()
        {
            try
            {
                string name = "";
                int price = 0;
                if (tbprice.Text != string.Empty && cbname.Text != null)
                {
                    name = cbname.Text;
                    price = int.Parse(tbprice.Text);
                }
                else
                {
                    MessageBox.Show("Enter Value", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                TEST t1 = new TEST(name, price);
                Connection.AddNewTest(t1);

                TESTS f1 = new TESTS();
                f1.Show();
                this.Hide();
            }
            catch (FormatException)
            {
                MessageBox.Show("Enter Name", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnaddtest_Click(object sender, EventArgs e)
        {
            ADD();
        }

        private void btnupdateTest_Click(object sender, EventArgs e)
        {
            UPDATE();
        }

        private void TESTS_Load(object sender, EventArgs e)
        {

            grid1.DataSource = Connection.GetWholeTableData("TEST");
            SqlDataReader myReader = Connection.GetTestNames();
            while (myReader.Read())
            {
                cbname.Items.Add(myReader[0].ToString());
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbname_SelectedValueChanged(object sender, EventArgs e)
        {
            string name = cbname.SelectedItem.ToString();
            TEST t = Connection.GiveTestDetails(name);
            cbname.Text = t.Name;
            tbprice.Text = Convert.ToString(t.Price);
        }

        private void DELETE()
        {
            try
            {
                string name = cbname.Text;
                int price = int.Parse(tbprice.Text);

                TEST t1 = new TEST(name, price);

                DialogResult result = MessageBox.Show("Do you want to delete record!", "WARNING", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    Connection.DeleteTest(t1);
                    MessageBox.Show("Test Record is Deleted!", "DELETE", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    TESTS f1 = new TESTS();
                    f1.Show();
                    this.Hide();
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Select Name", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            DELETE();
        }

        private void tbprice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == (Char)Keys.Enter)
            {
                ADD();
            }
        }


    }
}
