using StudentManagement;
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
    public partial class AddStudent : Form
    {
        public AddStudent()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            int age = int.Parse(txtAge.Text);
            string cls = txtClass.Text;

            // Add to static list
            Student.StudentsList.Add(new Student
            {
                Name = name,
                Age = age,
                Class = cls
            });

            MessageBox.Show("Student added successfully!");
            this.Close();
        }

        //private void btnSave_Click_1(object sender, EventArgs e)
        //{

        //}
    }
}
