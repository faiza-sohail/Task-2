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
    public partial class Dashboard3 : Form
    {
        private string filePath = "expenses.txt";
        public Dashboard3()
        {
            InitializeComponent();
            LoadExpenses();
        }

        private void Dashboard3_Load(object sender, EventArgs e)
        {

        }

        private void btnAddExpense_Click(object sender, EventArgs e)
        {
            AddExpenseForm addForm = new AddExpenseForm();
            addForm.ShowDialog();
            LoadExpenses();
        }

        private void LoadExpenses()
        {
            dgvExpenses.Rows.Clear();
            if (File.Exists(filePath))
            {
                var lines = File.ReadAllLines(filePath);
                foreach (var line in lines)
                {
                    var parts = line.Split('|'); // assuming '|' as delimiter
                    //dgvExpenses.Rows.Add(parts);
                }
            }
        }

        private void btnViewExpenses_Click(object sender, EventArgs e)
        {
            LoadExpenses();
            //Write code to display the added expenses!--------  :)
        }
    }
}
