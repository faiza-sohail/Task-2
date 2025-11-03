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
    public partial class Dashboard2 : Form
    {
        public Dashboard2()
        {
            InitializeComponent();
        }

        private void Dashboard2_Load(object sender, EventArgs e)
        {

        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            AddBookForm addBookForm = new AddBookForm();
            addBookForm.ShowDialog();
        }

        private void btnBorrowBook_Click(object sender, EventArgs e)
        {
            BorrowBookForm BookForm= new BorrowBookForm();  
            BookForm.ShowDialog();
        }

        private void btnBorrowedBook_Click(object sender, EventArgs e)
        {
          BorrowedBooksForm borrowedBookForm = new BorrowedBooksForm();
            borrowedBookForm.ShowDialog();

        }
    }
}
