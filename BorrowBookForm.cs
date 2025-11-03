using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Task_2.Program;

namespace Task_2
{
    public partial class BorrowBookForm : Form
    {
        public BorrowBookForm()
        {
            InitializeComponent();
        }

        private void BorrowBookForm_Load(object sender, EventArgs e)
        {
            dgvBooks.DataSource=LibraryData.Books.Where(b=>b.IsAvailable).ToList();
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            if(dgvBooks.CurrentRow != null)
            {
                Book selectedBook = (Book)dgvBooks.CurrentRow.DataBoundItem;
                selectedBook.IsAvailable = false;
                LibraryData.BorrowedBooks.Add(selectedBook);
               
                MessageBox.Show($"You have borrowed '{selectedBook.Title}' by {selectedBook.Author}.", "Success");
                dgvBooks.DataSource = LibraryData.Books.Where(b => b.IsAvailable).ToList();
            }
            else
            {
                MessageBox.Show("Please select a book to borrow.");
            }
        }
    }
}
