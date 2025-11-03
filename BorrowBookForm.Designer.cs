namespace Task_2
{
    partial class BorrowBookForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvBooks = new DataGridView();
            btnBorrow = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            SuspendLayout();
            // 
            // dgvBooks
            // 
            dgvBooks.BackgroundColor = SystemColors.ActiveCaptionText;
            dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBooks.Location = new Point(26, 43);
            dgvBooks.Name = "dgvBooks";
            dgvBooks.RowHeadersWidth = 62;
            dgvBooks.Size = new Size(960, 425);
            dgvBooks.TabIndex = 0;
            // 
            // btnBorrow
            // 
            btnBorrow.BackColor = Color.Peru;
            btnBorrow.Font = new Font("Georgia", 11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnBorrow.Location = new Point(404, 279);
            btnBorrow.Name = "btnBorrow";
            btnBorrow.Size = new Size(132, 34);
            btnBorrow.TabIndex = 1;
            btnBorrow.Text = "Borrow: ";
            btnBorrow.UseVisualStyleBackColor = false;
            btnBorrow.Click += btnBorrow_Click;
            // 
            // BorrowBookForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            BackgroundImage = Properties.Resources.Screenshot_2025_11_03_003942;
            ClientSize = new Size(1020, 512);
            Controls.Add(btnBorrow);
            Controls.Add(dgvBooks);
            Name = "BorrowBookForm";
            Text = "BorrowBookForm";
            Load += BorrowBookForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvBooks;
        private Button btnBorrow;
    }
}