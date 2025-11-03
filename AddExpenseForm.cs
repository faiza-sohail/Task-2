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
    public partial class AddExpenseForm : Form
    {
        private string filePath = "expenses.txt";
        public AddExpenseForm()
        {
            InitializeComponent();
            cmbExpenseType.Items.AddRange(new string[] { "Food", "Transport", "Bills", "Other" });
            cmbExpenseType.SelectedIndex = 0;
        }

        private void AddExpenseForm_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAmount.Text) || !double.TryParse(txtAmount.Text, out double amount))
            {
                MessageBox.Show("Enter a valid amount");
                return;
            }

            string type = cmbExpenseType.Text;
            string date = dtpDate.Value.ToShortDateString();
            string desc = txtDescription.Text;

            string record = $"{type}|{amount}|{date}|{desc}";

            File.AppendAllText(filePath, record + Environment.NewLine);
            MessageBox.Show("Expense saved!");
            this.Close();
        }
    }
    
}
