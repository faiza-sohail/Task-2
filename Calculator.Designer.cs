namespace Task_2
{
    partial class Calculator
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Calculator));
            txtNum1 = new TextBox();
            txtNum2 = new TextBox();
            btnAdd = new Button();
            btnSubtract = new Button();
            btnMultiply = new Button();
            btnDivide = new Button();
            btnHistory = new Button();
            lblResult = new Label();
            SuspendLayout();
            // 
            // txtNum1
            // 
            txtNum1.Location = new Point(299, 130);
            txtNum1.Name = "txtNum1";
            txtNum1.Size = new Size(150, 31);
            txtNum1.TabIndex = 0;
            // 
            // txtNum2
            // 
            txtNum2.Location = new Point(299, 200);
            txtNum2.Name = "txtNum2";
            txtNum2.Size = new Size(150, 31);
            txtNum2.TabIndex = 1;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(88, 72);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Add + :";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click_1;
            // 
            // btnSubtract
            // 
            btnSubtract.Location = new Point(88, 130);
            btnSubtract.Name = "btnSubtract";
            btnSubtract.Size = new Size(112, 34);
            btnSubtract.TabIndex = 3;
            btnSubtract.Text = "Subtract - :";
            btnSubtract.UseVisualStyleBackColor = true;
            btnSubtract.Click += btnSubtract_Click_1;
            // 
            // btnMultiply
            // 
            btnMultiply.Location = new Point(88, 186);
            btnMultiply.Name = "btnMultiply";
            btnMultiply.Size = new Size(112, 34);
            btnMultiply.TabIndex = 4;
            btnMultiply.Text = "Multiply * :";
            btnMultiply.UseVisualStyleBackColor = true;
            btnMultiply.Click += btnMultiply_Click_1;
            // 
            // btnDivide
            // 
            btnDivide.Location = new Point(88, 245);
            btnDivide.Name = "btnDivide";
            btnDivide.Size = new Size(112, 34);
            btnDivide.TabIndex = 5;
            btnDivide.Text = "Division / :";
            btnDivide.UseVisualStyleBackColor = true;
            btnDivide.Click += btnDivide_Click_1;
            // 
            // btnHistory
            // 
            btnHistory.Location = new Point(190, 315);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new Size(112, 34);
            btnHistory.TabIndex = 6;
            btnHistory.Text = "History!";
            btnHistory.UseVisualStyleBackColor = true;
            btnHistory.Click += btnHistory_Click;
            // 
            // lblResult
            // 
            lblResult.Location = new Point(371, 351);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(150, 25);
            lblResult.TabIndex = 7;
            lblResult.Text = "Result:";
            // 
            // Calculator
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(lblResult);
            Controls.Add(btnHistory);
            Controls.Add(btnDivide);
            Controls.Add(btnMultiply);
            Controls.Add(btnSubtract);
            Controls.Add(btnAdd);
            Controls.Add(txtNum2);
            Controls.Add(txtNum1);
            DoubleBuffered = true;
            Name = "Calculator";
            Text = "Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNum1;
        private TextBox txtNum2;
        private Button btnAdd;
        private Button btnSubtract;
        private Button btnMultiply;
        private Button btnDivide;
        private Button btnHistory;
        private Label lblResult;
    }
}