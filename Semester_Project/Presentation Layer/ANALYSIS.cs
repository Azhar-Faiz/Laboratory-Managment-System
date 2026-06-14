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

namespace Semester_Project.Presentation_Layer
{
    public partial class ANALYSIS : Form
    {
        public ANALYSIS()
        {
            InitializeComponent();
        }

        public object Connnection { get; private set; }

        private void btnBack_Click(object sender, EventArgs e)
        {
            EXPENDITURES f1 = new EXPENDITURES();
            f1.Show();
            this.Hide();
        }

        private void tbgas_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string month = (tbnum.Text);
                
                int num = int.Parse(month);
                if(num >=1 && num <= 9)
                {
                    month = "0" + month;
                }
                
                if (num >= 1 && num <= 12)
                {
                    tbexp.Text = Connection.GetExpenses(month).ToString();
                    tbincome.Text = Connection.GetPrice(num).ToString();

                    int exp = Connection.GetExpenses(month);
                    int income = Connection.GetPrice(num);
                    int profit = income - exp;
                    if (profit > 0)
                    {
                        lblstatment.Text = "During this month, Company Earned " + profit;
                    }
                    else if (profit == 0)
                    {
                        lblstatment.Text = "During this month, Company Earned NOTHING";
                    }
                    else
                    {
                        lblstatment.Text = "During this month, Company faced lose of " + profit;
                    }

                }
                else
                {
                    MessageBox.Show("1 - 12", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Enter Integer", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
