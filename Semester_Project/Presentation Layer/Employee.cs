using Semester_Project.Business_Layer;
using Semester_Project.Presentation_Layer;
using System.Data.Sql;
using System.Data.SqlClient;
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

namespace Semester_Project
{
    public partial class Employee : Form
    {
        public Employee()
        {
            InitializeComponent();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Employee_Load(object sender, EventArgs e)
        {
            grid1.DataSource = Connection.GetWholeTableData("LAB_TECHNICIAN");
            SqlDataReader myReader = Connection.GetEmployeeIDs();
            while (myReader.Read())
            {
                cbids.Items.Add(myReader[0].ToString());
            }
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            Presentation_Layer.ADMIN f1 = new Presentation_Layer.ADMIN();
            f1.Show();
            this.Hide();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            int id = 0;
            int age = 0;
            try
            {
                if (cbids.Text != string.Empty)
                {
                    id = int.Parse(cbids.Text);
                }
                else
                {
                    MessageBox.Show("Enter Employee ID", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                string name = tbname.Text;
                string cnic = tbcnic.Text;
                if (tbage.Text != string.Empty)
                {
                    age = int.Parse(tbage.Text);
                }
                else
                {
                    age = 25;
                }
                string address = tbaddress.Text;
                string gender = "";
                if (rbMale.Checked)
                {
                    gender = "Male";
                }
                else
                {
                    gender = "Female";
                }
                int experience = int.Parse(tbexperience.Text);
                string Qualification = tbdegree.Text;
                string uni = tbuni.Text;
                string number = tbcellnumber.Text;
                int salary = int.Parse(tbsalary.Text);

                LAB_TECHNICIAN e1 = new LAB_TECHNICIAN(id, name, address, number, age, gender, salary, cnic, Qualification, uni, experience);
                Connection.AddEmployee(e1);

                Employee f1 = new Employee();
                f1.Show();
                this.Hide();
            }
            catch (FormatException)
            {
                MessageBox.Show("Fill all data", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            int id = 0;
            try
            {
                if(cbids.Text != string.Empty)
                {
                    id = int.Parse(cbids.Text);

                    DialogResult result = MessageBox.Show("Do you want to delete record!", "WARNING", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if(result == DialogResult.Yes)
                    {
                        Connection.DeleteEmployeeRecord(id);
                        MessageBox.Show("Employee Record deleted", "DELETE", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        Employee f1 = new Employee();
                        f1.Show();
                        this.Hide();
                    }
                }
                else
                {
                    MessageBox.Show("Select Employee ID", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Choose Interger", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            try
            {

                int id = 0;
                int age = 0;
                if (cbids.Text != string.Empty)
                {
                    id = int.Parse(cbids.Text);
                }
                string name = tbname.Text;
                string cnic = tbcnic.Text;
                if (tbage.Text != string.Empty)
                {
                    age = int.Parse(tbage.Text);
                }
                else
                {
                    age = 25;
                }
                string address = tbaddress.Text;
                string gender = "";
                if (rbMale.Checked)
                {
                    gender = "Male";
                }
                else if (rbfemale.Checked)
                {
                    gender = "Female";
                }
                else
                {
                    gender = "Not Specified";
                }
                int experience = int.Parse(tbexperience.Text);
                string Qualification = tbdegree.Text;
                string uni = tbuni.Text;
                string number = tbcellnumber.Text;
                int salary = int.Parse(tbsalary.Text);

                LAB_TECHNICIAN e1 = new LAB_TECHNICIAN(id, name, address, number, age, gender, salary, cnic, Qualification, uni, experience);

                Connection.UpdateEmpRecord(e1);


                Employee f1 = new Employee();
                f1.Show();
                this.Hide();
            }
            catch (FormatException)
            {
                MessageBox.Show("Fill Correct Data", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbids_SelectedValueChanged(object sender, EventArgs e)
        {
            int id = int.Parse(cbids.Text);
            LAB_TECHNICIAN l = Connection.GetEmployeeDetails(id);
            cbids.Text = l.Employee_Id.ToString();
            tbname.Text = l.Name;
            tbage.Text = l.Age.ToString();
            if (l.Gender == "Male")
            {
                rbMale.Checked = true;
            }
            else
            {
                rbfemale.Checked = true;
            }
            tbdegree.Text = l.Degree;
            tbuni.Text = l.University;
            tbexperience.Text = l.Experience.ToString();
            tbcellnumber.Text = l.CellNumber;
            tbaddress.Text = l.Address;
            tbsalary.Text = l.Salary.ToString();
        }
    }
}
