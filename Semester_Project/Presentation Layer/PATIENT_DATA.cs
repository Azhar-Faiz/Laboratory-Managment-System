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
using Semester_Project.Business_Layer;

namespace Semester_Project.Presentation_Layer
{
    public partial class PATIENT_DATA : Form
    {
        public PATIENT_DATA()
        {
            InitializeComponent();
        }

        private void ADD()
        {
            try
            {
                string name = tbname.Text;
                int age = 0;
                if (tbage.Text == "")
                {
                    age = 20;
                }
                else
                {
                    age = int.Parse(tbage.Text);
                }
                string gender;
                if (rbMale.Checked)
                {
                    gender = "Male";
                }
                else
                {
                    gender = "Female";
                }
                int id = int.Parse(cbids.Text);
                string date = tbdate.Text;
                string cellNumber = tbcellnumber.Text;
                string refferBy = tbrefferby.Text;
                string sampleType = tbsampletype.Text;
                string address = tbaddress.Text;

                PATIENT p1 = new PATIENT(id, name, address, cellNumber, age, gender, sampleType, refferBy, date);

                bool answer = Connection.AddNewPatient(p1);
                if(answer == true)
                {
                    PATIENT_TEST f1 = new PATIENT_TEST();
                    f1.Show();
                    this.Close();
                }

            }
            catch (FormatException)
            {
                MessageBox.Show("Fill all data", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void PATIENT_DATA_Load(object sender, EventArgs e)
        {

            grid1.DataSource = Connection.GetWholeTableData("PATIENT");
            SqlDataReader myReader = Connection.GetPateintIDs();
            while (myReader.Read())
            {
                cbids.Items.Add(myReader[0].ToString());
            }
        }

        private void btnHOme_Click(object sender, EventArgs e)
        {
            HOME f1 = new HOME();
            f1.Show();
            this.Hide();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbids_SelectedValueChanged(object sender, EventArgs e)
        {
            int id = int.Parse(cbids.Text);
            PATIENT p1 = Connection.GetPatientDetails(id);
            cbids.Text = Convert.ToString(p1.Patient_Id);
            tbname.Text = p1.Name;
            tbage.Text = Convert.ToString(p1.Age);
            tbdate.Text = p1.ArrivalDate;
            tbcellnumber.Text = p1.CellNumber;
            tbrefferby.Text = p1.RefferBy;
            tbsampletype.Text = p1.SampleType;
            tbaddress.Text = p1.Address;
            if (p1.Gender == "Male")
            {
                rbMale.Checked = true;
            }
            else if (p1.Gender == "Female")
            {
                rbfemale.Checked = true;
            }
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            ADD();
        }

        private void tbaddress_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (Char)Keys.Enter)
            {
                ADD();
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(cbids.Text);
                string name = tbname.Text;
                int age = int.Parse(tbage.Text);
                string gender = "";
                if (rbMale.Checked)
                {
                    gender = "Male";
                }
                else
                {
                    gender = "Female";
                }
                string date = tbdate.Text;
                string cellNumber = tbcellnumber.Text;
                string refferBy = tbrefferby.Text;
                string sampletype = tbsampletype.Text;
                string address = tbaddress.Text;

                PATIENT p1 = new PATIENT(id, name, address, cellNumber, age, gender, sampletype, refferBy, date);

                Connection.UpdatePatientData(p1,id);
                

                PATIENT_DATA f1 = new PATIENT_DATA();
                f1.Show();
                this.Hide();
            }
            catch (FormatException)
            {
                MessageBox.Show("Fill all data", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void DELETE()
        {
            try
            {
                if (cbids.SelectedItem != null)
                {
                    int id = int.Parse(cbids.Text);
                    DialogResult Result = MessageBox.Show("Do you want to Delete Record!", "WARNING", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if(Result == DialogResult.Yes)
                    {
                        Connection.DeletePatient(id);
                        MessageBox.Show("Patient Record Deleted!", "DELETE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        PATIENT_DATA f1 = new PATIENT_DATA();
                        f1.Show();
                        this.Hide();
                    }
                    
                }
                else
                {
                    MessageBox.Show("Invalid Patient ID", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            catch (Exception)
            {
                MessageBox.Show("Error!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            DELETE();
        }

        private void btnreport_Click(object sender, EventArgs e)
        {
            if (cbids.Text != string.Empty)
            {
                printPreviewDialog1.Document = printDocument1;
                printDocument1.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize("Invoice", 285, 200);
                printPreviewDialog1.ShowDialog();
            }
            else
            {
                MessageBox.Show("Select Patient ID", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnpatienttests_Click(object sender, EventArgs e)
        {
            PATIENT_TEST_ADD f1 = new PATIENT_TEST_ADD();
            f1.Show();
            this.Hide();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            int id = int.Parse(cbids.Text);
            PATIENT p1 = Connection.GetPatientDetails(id);
            REPORT r1 = Connection.GetPriceInfo(id);
            e.Graphics.FillRectangle(Brushes.MediumSlateBlue, e.Graphics.VisibleClipBounds);
            e.Graphics.DrawString("Laboratory Management System", new Font("Impact", 14), Brushes.White, new Point(10, 5));
            int y = 30;
            e.Graphics.DrawString("Patient ID: " + p1.Patient_Id, new Font("Segoe UI", 12), Brushes.Black, new Point(10, y));
            y += 20;
            e.Graphics.DrawString("Patient Name: " + p1.Name, new Font("Segoe UI", 12), Brushes.Black, new Point(10, y));
            y += 20;
            e.Graphics.DrawString("Patient Age: " + p1.Age, new Font("Segoe UI", 12), Brushes.Black, new Point(10, y));
            y += 20;
            e.Graphics.DrawString("Cell Number: " + p1.CellNumber, new Font("Segoe UI", 12), Brushes.Black, new Point(10, y));
            y += 20;
            e.Graphics.DrawString("Total Tests: " + Connection.GetTestQuantity(id), new Font("Segoe UI", 12), Brushes.Black, new Point(10, y));
            y += 20;
            e.Graphics.DrawString("Total Price: " + r1.Total, new Font("Segoe UI", 12), Brushes.Black, new Point(10, y));
            y += 20;
            e.Graphics.DrawString("Discount: " + r1.Discount, new Font("Segoe UI", 12), Brushes.Black, new Point(10, y));
            y += 20;
            e.Graphics.DrawString("Payable Amount: " + r1.Amount, new Font("Segoe UI", 12), Brushes.Black, new Point(10, y));

        }

    }
}
