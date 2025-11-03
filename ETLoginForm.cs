using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Task_2
{
    public partial class ETLoginForm : Form
    {
        public ETLoginForm()
        {
            InitializeComponent();
        }

        private void ETLoginForm_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "admin" && txtPassword.Text == "admin")
            {
                Dashboard3 dashboard = new Dashboard3();
                dashboard.Show();
                this.Hide();

            }
            else
            {
                MessageBox.Show("Invalid Login");
            }
        }
    }

}