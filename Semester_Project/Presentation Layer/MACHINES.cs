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
using Semester_Project.Business_Layer;

namespace Semester_Project
{
    public partial class MACHINES : Form
    {
        public MACHINES()
        {
            InitializeComponent();
        }

        private void ADD()
        {
            try
            {
                int id = int.Parse(cbid.Text);
                string cname = tbcompany.Text;
                string mname = tbname.Text;
                string model = tbmodel.Text;
                int warrenty = int.Parse(tbwarrenty.Text);
                int price = int.Parse(tbprice.Text);
                string date = tbdate.Text;

                MACHINE m1 = new MACHINE(id, mname, cname, model, price, date, warrenty);

                Connection.AddMachineData(m1);

                MACHINES f1 = new MACHINES();
                f1.Show();
                this.Hide();
            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid ID", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            ADD();
        }

        private void btnhome_Click(object sender, EventArgs e)
        {
            HOME f1 = new HOME();
            f1.Show();
            this.Hide();
        }

        private void tbwarrenty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (Char)Keys.Enter)
            {
                ADD();
            }
        }

        private void MACHINES_Load(object sender, EventArgs e)
        {
            grid1.DataSource = Connection.GetWholeTableData("MACHINE");
            SqlDataReader myReader = Connection.GetMachineIds();
            while (myReader.Read())
            {
                cbid.Items.Add(myReader[0].ToString());
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbid_SelectedValueChanged(object sender, EventArgs e)
        {
            int id = int.Parse(cbid.Text);
            MACHINE m = Connection.GetMachineDetaile(id);
            tbname.Text = m.Name;
            tbcompany.Text = m.Company;
            tbmodel.Text = m.Model;
            tbprice.Text = Convert.ToString(m.Price);
            tbdate.Text = m.DateofPurchase;
            tbwarrenty.Text = Convert.ToString(m.Warrenty);
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(cbid.Text);
                string cname = tbcompany.Text;
                string mname = tbname.Text;
                string model = tbmodel.Text;
                int warrenty = int.Parse(tbwarrenty.Text);
                int price = int.Parse(tbprice.Text);
                string date = tbdate.Text;

                MACHINE m = new MACHINE(id, mname, cname, model, price, date, warrenty);
                Connection.UpdateMachineRecord(m);
                MessageBox.Show("Machine Record Updated!", "UPDATE", MessageBoxButtons.OK, MessageBoxIcon.Information);

                MACHINES f1 = new MACHINES();
                f1.Show();
                this.Hide();
            }
            catch (FormatException)
            {
                MessageBox.Show("Fill all Data", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(cbid.Text);

                DialogResult result = MessageBox.Show("Do you want to delete record!", "WARNING", MessageBoxButtons.YesNo, MessageBoxIcon.Warning); ;
                if(result == DialogResult.Yes)
                {
                    Connection.DeleteMachineRecord(id);

                    MessageBox.Show("Record Deleted!", "DELETE", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    MACHINES f1 = new MACHINES();
                    f1.Show();
                    this.Hide();
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Select ID", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }
    }
}
