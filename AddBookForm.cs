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
    public partial class AddBookForm : Form
    {
        public AddBookForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            string author = txtAuthor.Text.Trim();
            if (!string.IsNullOrWhiteSpace(title) && !string.IsNullOrWhiteSpace(author))
            {
                LibraryData.Books.Add(new Book(title, author));
                MessageBox.Show("Book added successfully!");
                
            }
            else
            {
                MessageBox.Show("Please enter both title and author.");
            }
            txtTitle.Clear();
            txtAuthor.Clear();
        }
    }
}
