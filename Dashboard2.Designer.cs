namespace Task_2
{
    partial class Dashboard2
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
            btnAddBook = new Button();
            btnBorrowBook = new Button();
            btnBorrowedBook = new Button();
            SuspendLayout();
            // 
            // btnAddBook
            // 
            btnAddBook.BackColor = SystemColors.ActiveCaptionText;
            btnAddBook.Font = new Font("Georgia", 11F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnAddBook.ForeColor = SystemColors.ButtonHighlight;
            btnAddBook.Location = new Point(393, 98);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(162, 34);
            btnAddBook.TabIndex = 0;
            btnAddBook.Text = "Add Book";
            btnAddBook.UseVisualStyleBackColor = false;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // btnBorrowBook
            // 
            btnBorrowBook.BackColor = SystemColors.ActiveCaptionText;
            btnBorrowBook.Font = new Font("Georgia", 11F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnBorrowBook.ForeColor = SystemColors.ButtonHighlight;
            btnBorrowBook.Location = new Point(393, 200);
            btnBorrowBook.Name = "btnBorrowBook";
            btnBorrowBook.Size = new Size(162, 34);
            btnBorrowBook.TabIndex = 1;
            btnBorrowBook.Text = "Borrow Book";
            btnBorrowBook.UseVisualStyleBackColor = false;
            btnBorrowBook.Click += btnBorrowBook_Click;
            // 
            // btnBorrowedBook
            // 
            btnBorrowedBook.BackColor = SystemColors.ActiveCaptionText;
            btnBorrowedBook.Font = new Font("Georgia", 11F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnBorrowedBook.ForeColor = SystemColors.ButtonHighlight;
            btnBorrowedBook.Location = new Point(393, 300);
            btnBorrowedBook.Name = "btnBorrowedBook";
            btnBorrowedBook.Size = new Size(162, 34);
            btnBorrowedBook.TabIndex = 2;
            btnBorrowedBook.Text = "Borrowed Book";
            btnBorrowedBook.UseVisualStyleBackColor = false;
            btnBorrowedBook.Click += btnBorrowedBook_Click;
            // 
            // Dashboard2
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Screenshot_2025_11_02_225713;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBorrowedBook);
            Controls.Add(btnBorrowBook);
            Controls.Add(btnAddBook);
            DoubleBuffered = true;
            Name = "Dashboard2";
            Text = "Dashboard2";
            Load += Dashboard2_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnAddBook;
        private Button btnBorrowBook;
        private Button btnBorrowedBook;
    }
}