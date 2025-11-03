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
    public partial class Calculator : Form
    {
        public Calculator()
        {
            InitializeComponent();
        }
        // Create a List to store calculation history
        public static List<string> calculationHistory = new List<string>();

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            double num1 = double.Parse(txtNum1.Text);
            double num2 = double.Parse(txtNum2.Text);
            double result = num1 + num2;

            lblResult.Text = "Result: " + result;
            calculationHistory.Add($"{num1} + {num2} = {result}");
        }

        private void btnSubtract_Click_1(object sender, EventArgs e)
        {
            double num1 = double.Parse(txtNum1.Text);
            double num2 = double.Parse(txtNum2.Text);
            double result = num1 - num2;
            lblResult.Text = "Result: " + result;
            calculationHistory.Add($"{num1} - {num2} = {result}");
        }

        private void btnMultiply_Click_1(object sender, EventArgs e)
        {
            double num1 = double.Parse(txtNum1.Text);
            double num2 = double.Parse(txtNum2.Text);
            double result = num1 * num2;
            lblResult.Text = "Result: " + result;
            calculationHistory.Add($"{num1} * {num2} = {result}");
        }

        private void btnDivide_Click_1(object sender, EventArgs e)
        {
            double num1 = double.Parse(txtNum1.Text);
            double num2 = double.Parse(txtNum2.Text);

            if (num2 == 0)
            {
                MessageBox.Show("Cannot divide by zero!");
                return;
            }

            double result = num1 / num2;
            lblResult.Text = "Result: " + result;
            calculationHistory.Add($"{num1} / {num2} = {result}");
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
           HistoryForm HF = new HistoryForm();
            HF.ShowDialog();    

        }
    }

}