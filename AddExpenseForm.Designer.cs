namespace Task_2
{
    partial class AddExpenseForm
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
            cmbExpenseType = new ComboBox();
            txtAmount = new TextBox();
            txtDescription = new TextBox();
            dtpDate = new DateTimePicker();
            btnSave = new Button();
            SuspendLayout();
            // 
            // cmbExpenseType
            // 
            cmbExpenseType.FormattingEnabled = true;
            cmbExpenseType.Location = new Point(322, 164);
            cmbExpenseType.Name = "cmbExpenseType";
            cmbExpenseType.Size = new Size(182, 33);
            cmbExpenseType.TabIndex = 0;
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(561, 129);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(150, 31);
            txtAmount.TabIndex = 1;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(561, 208);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(150, 31);
            txtDescription.TabIndex = 2;
            // 
            // dtpDate
            // 
            dtpDate.Location = new Point(322, 277);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(300, 31);
            dtpDate.TabIndex = 3;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(322, 356);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(112, 34);
            btnSave.TabIndex = 4;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // AddExpenseForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Screenshot_2025_10_30_124412;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1020, 512);
            Controls.Add(btnSave);
            Controls.Add(dtpDate);
            Controls.Add(txtDescription);
            Controls.Add(txtAmount);
            Controls.Add(cmbExpenseType);
            DoubleBuffered = true;
            Name = "AddExpenseForm";
            Text = "AddExpenseForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbExpenseType;
        private TextBox txtAmount;
        private TextBox txtDescription;
        private DateTimePicker dtpDate;
        private Button btnSave;
    }
}