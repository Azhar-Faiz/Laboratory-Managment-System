using Semester_Project.Business_Layer;
using Semester_Project.Data_Layer;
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

namespace Semester_Project.Presentation_Layer
{
    public partial class EXPENDITURES : Form
    {
        string date;
        private static int Total;

        public EXPENDITURES()
        {
            InitializeComponent();
            grid1.ForeColor = Color.Black;
        }

        private void btnHOme_Click(object sender, EventArgs e)
        {
            ADMIN f1 = new ADMIN();
            f1.Show();
            this.Hide();
        }

        private void EXPENDITURES_Load(object sender, EventArgs e)
        {
            grid1.DataSource = Connection.GetWholeTableData("EXPENDITURE");
            SqlDataReader myReader = Connection.GetExpDate();
            while (myReader.Read())
            {
                cbdate.Items.Add(myReader[0].ToString());
            }
        }

        private void cbdate_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                date = cbdate.Text;
                EXPENDITURE e1 = Connection.GetExpDetails(date);
                tbelect.Text = Convert.ToString(e1.ElectricityBill);
                tbwater.Text = Convert.ToString(e1.WaterBill);
                tbgas.Text = Convert.ToString(e1.GasBill);
                tbmachine.Text = Convert.ToString(e1.MachineExp);
            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid Date", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            try
            {
                date = cbdate.Text;
                int elecbill = int.Parse(tbelect.Text);
                int gasbill = int.Parse(tbgas.Text);
                int waterbill = int.Parse(tbwater.Text);
                int machinebill = int.Parse(tbmachine.Text);

                EXPENDITURE e1 = new EXPENDITURE(date, elecbill, gasbill, waterbill, machinebill);

                Connection.UpdateExp(e1);
                MessageBox.Show("Expenditure Record Updated!", "UPDATE!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                EXPENDITURES f1 = new EXPENDITURES();
                f1.Show();
                this.Hide();

            }
            catch (FormatException)
            {
                MessageBox.Show("Fill all Data", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tbtotal_Click(object sender, EventArgs e)
        {
            date = cbdate.Text;
            int elecbill = int.Parse(tbelect.Text);
            int gasbill = int.Parse(tbgas.Text);
            int waterbill = int.Parse(tbwater.Text);
            int machinebill = int.Parse(tbmachine.Text);
            EXPENDITURE e1 = new EXPENDITURE(date, elecbill, gasbill, waterbill, machinebill);
            tbtotal.Text = Convert.ToString(e1.Total);
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            try
            {
                date = cbdate.Text;
                int elecbill = int.Parse(tbelect.Text);
                int gasbill = int.Parse(tbgas.Text);
                int waterbill = int.Parse(tbwater.Text);
                int machinebill = int.Parse(tbmachine.Text);
                Total = elecbill + gasbill + waterbill + machinebill;

                EXPENDITURE e1 = new EXPENDITURE(date, elecbill, gasbill, waterbill, machinebill);
                Connection.AddExpRecord(e1);

                EXPENDITURES f1 = new EXPENDITURES();
                f1.Show();
                this.Hide();
            }
            catch (FormatException)
            {
                MessageBox.Show("Fill all Data \nIf a field is Empty, Put Zero(0)", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                date = cbdate.Text;

                DialogResult result = MessageBox.Show("Do you want to delete record!", "WARNING", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if(result == DialogResult.Yes)
                {
                    Connection.DeleteExpRecord(date);

                    MessageBox.Show("Record Deleted Successfully!", "DELETE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    EXPENDITURES f1 = new EXPENDITURES();
                    f1.Show();
                    this.Hide();
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid Date", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnanalysis_Click(object sender, EventArgs e)
        {
            ANALYSIS f1 = new ANALYSIS();
            f1.Show();
            this.Hide();
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Do you want to Erase all record!", "WARNING", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if(result == DialogResult.Yes)
            {
                Connection.TruncateExp();
                MessageBox.Show("All Record Deleted!", "DELETE", MessageBoxButtons.OK, MessageBoxIcon.Information);

                EXPENDITURES f1 = new EXPENDITURES();
                f1.Show();
                this.Hide();
            }
            
        }
    }
}
