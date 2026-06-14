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

namespace Semester_Project.Presentation_Layer
{
    public partial class PATIENT_TEST : Form
    {
        int total = 0;

        public PATIENT_TEST()
        {
            InitializeComponent();
        }

        private void SendData()
        {
            int id = int.Parse(cbids.Text);
            string test = cbtests.Text;

            REPORT pt1 = new REPORT(id, test);
            Connection.PatientTest(pt1);

        }

        private void PATIENT_TEST_Load(object sender, EventArgs e)
        {
            SqlDataReader myReader1 = Connection.GetPateintIDs();
            while (myReader1.Read())
            {
                cbids.Items.Add(myReader1[0].ToString());
            }

            SqlDataReader myReader = Connection.GetTestNames();

            while (myReader.Read())
            {
                string a = myReader[0].ToString();
                cbtests.Items.Add(a);
            }

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbtests_SelectedValueChanged(object sender, EventArgs e)
        {
            
            string name = cbtests.Text;
            if (!lblnames.Text.Contains(name))
            {
                SendData();
                lblnames.Text += name + Environment.NewLine;
                total += Connection.GetTestPrice(name);
                tbprice.Text = total.ToString();
            }
            else
            {
                MessageBox.Show("This item is already selected.", "DUPLICATION", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tbprice_Click(object sender, EventArgs e)
        {

        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                string date = datetime.Value.ToShortDateString();
                int id = int.Parse(cbids.Text);
                int total = int.Parse(tbprice.Text);
                int discount = int.Parse(tbdiscount.Text);
                int amount = int.Parse(tbpay.Text);

                REPORT r1 = new REPORT(total, discount, amount, date);

                Connection.EnterAmount(r1, id);
                MessageBox.Show("Data Entered Successfully!", "ADD", MessageBoxButtons.OK, MessageBoxIcon.Information);

                PATIENT_DATA f1 = new PATIENT_DATA();
                f1.Show();
                this.Hide();
            }
            catch (FormatException)
            {
                MessageBox.Show("Fill all Data\nIf anf field is ZERO put zero(0)", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }   
        }

        private void tbdiscount_TextChanged(object sender, EventArgs e)
        {
            int total = int.Parse(tbprice.Text);
            int discount = 0;
            if (!string.IsNullOrEmpty(tbdiscount.Text))
            {
                if (!int.TryParse(tbdiscount.Text, out discount))
                {
                    MessageBox.Show("Numbers Only", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                discount = 0;
            }
            int ans = total - discount;
            tbpay.Text = ans.ToString();
        }

        private void tbprice_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
