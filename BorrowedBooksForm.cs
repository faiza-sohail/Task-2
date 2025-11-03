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
    public partial class BorrowedBooksForm : Form
    {
        public BorrowedBooksForm()
        {
            InitializeComponent();
        }

        private void BorrowedBooksForm_Load(object sender, EventArgs e)
        {
           dgvBorrowedBooks.DataSource = LibraryData.BorrowedBooks;
        }
    }
}
