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
    public partial class ViewStudent : Form
    {
        public ViewStudent()
        {
            InitializeComponent();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                var student = (Student)dataGridView1.CurrentRow.DataBoundItem;
                Student.StudentsList.Remove(student);

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = Student.StudentsList;

                MessageBox.Show("Student deleted successfully!");
            }
        }
        
        private void ViewStudent_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = Student.StudentsList;
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
