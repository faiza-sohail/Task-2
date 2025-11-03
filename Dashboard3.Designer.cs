namespace Task_2
{
    partial class Dashboard3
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
            btnAddExpense = new Button();
            btnViewExpenses = new Button();
            dgvExpenses = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvExpenses).BeginInit();
            SuspendLayout();
            // 
            // btnAddExpense
            // 
            btnAddExpense.Location = new Point(178, 86);
            btnAddExpense.Name = "btnAddExpense";
            btnAddExpense.Size = new Size(152, 34);
            btnAddExpense.TabIndex = 0;
            btnAddExpense.Text = "AddExpense: ";
            btnAddExpense.UseVisualStyleBackColor = true;
            btnAddExpense.Click += btnAddExpense_Click;
            // 
            // btnViewExpenses
            // 
            btnViewExpenses.Location = new Point(163, 183);
            btnViewExpenses.Name = "btnViewExpenses";
            btnViewExpenses.Size = new Size(152, 34);
            btnViewExpenses.TabIndex = 1;
            btnViewExpenses.Text = "View Expenses:";
            btnViewExpenses.UseVisualStyleBackColor = true;
            btnViewExpenses.Click += btnViewExpenses_Click;
            // 
            // dgvExpenses
            // 
            dgvExpenses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvExpenses.Location = new Point(354, 65);
            dgvExpenses.Name = "dgvExpenses";
            dgvExpenses.RowHeadersWidth = 62;
            dgvExpenses.Size = new Size(360, 225);
            dgvExpenses.TabIndex = 2;
            // 
            // Dashboard3
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Screenshot_2025_10_30_124412;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1020, 512);
            Controls.Add(dgvExpenses);
            Controls.Add(btnViewExpenses);
            Controls.Add(btnAddExpense);
            DoubleBuffered = true;
            Name = "Dashboard3";
            Text = "Dashboard3";
            ((System.ComponentModel.ISupportInitialize)dgvExpenses).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnAddExpense;
        private Button btnViewExpenses;
        private DataGridView dgvExpenses;
    }
}