using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Semester_Project
{
    public partial class HELP : Form
    {
        public HELP()
        {
            InitializeComponent();
        }

        private void HELP_Load(object sender, EventArgs e)
        {

        }

        private void btnsuggestion_Click(object sender, EventArgs e)
        {
            SUGGESTION f1 = new SUGGESTION();
            f1.Show();
            this.Hide();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            HOME f1 = new HOME();
            f1.Show();
            this.Hide();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
