namespace Task_2
{
    partial class HistoryForm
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
            lstHistory = new ListBox();
            btnClose = new Button();
            SuspendLayout();
            // 
            // lstHistory
            // 
            lstHistory.BackColor = SystemColors.InactiveCaptionText;
            lstHistory.ForeColor = Color.Yellow;
            lstHistory.FormattingEnabled = true;
            lstHistory.ItemHeight = 25;
            lstHistory.Location = new Point(272, 113);
            lstHistory.Name = "lstHistory";
            lstHistory.Size = new Size(180, 129);
            lstHistory.TabIndex = 0;
            // 
            // btnClose
            // 
            btnClose.BackgroundImage = Properties.Resources.Screenshot_2025_11_03_021355;
            btnClose.Location = new Point(309, 264);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(112, 34);
            btnClose.TabIndex = 1;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += button1_Click;
            // 
            // HistoryForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(800, 450);
            Controls.Add(btnClose);
            Controls.Add(lstHistory);
            DoubleBuffered = true;
            Name = "HistoryForm";
            Text = "HistoryForm";
            ResumeLayout(false);
        }

        #endregion

        private ListBox lstHistory;
        private Button btnClose;
    }
}