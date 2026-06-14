using Semester_Project.Data_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Semester_Project.Presentation_Layer
{
    public partial class PATIENT_TEST_ADD : Form
    {
        public PATIENT_TEST_ADD()
        {
            InitializeComponent();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void INVOICE_Load(object sender, EventArgs e)
        {
            SqlDataReader myReader = Connection.GetPateintIDs();
            while (myReader.Read())
            {
                cbids.Items.Add(myReader[0].ToString());
            }
        }

        private void cbids_SelectedValueChanged(object sender, EventArgs e)
        {
            lbltest.Text = "";
            int id = int.Parse(cbids.Text);
            SqlDataReader myReader = Connection.GetPatientTestName(id);
            while (myReader.Read())
            {
                lbltest.Text += myReader[0].ToString() + Environment.NewLine;
            }
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            PATIENT_DATA f1 = new PATIENT_DATA();
            f1.Show();
            this.Hide();
        }
    }
}
