namespace Task_2
{
    partial class Dashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            btnAddStudent = new Button();
            btnViewStudents = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // btnAddStudent
            // 
            btnAddStudent.BackColor = Color.SteelBlue;
            btnAddStudent.Font = new Font("Georgia", 11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnAddStudent.ForeColor = SystemColors.ButtonHighlight;
            btnAddStudent.Location = new Point(467, 130);
            btnAddStudent.Name = "btnAddStudent";
            btnAddStudent.Size = new Size(210, 54);
            btnAddStudent.TabIndex = 0;
            btnAddStudent.Text = "Add Student?";
            btnAddStudent.UseVisualStyleBackColor = false;
            btnAddStudent.Click += btnAddStudent_Click;
            // 
            // btnViewStudents
            // 
            btnViewStudents.BackColor = Color.SteelBlue;
            btnViewStudents.Font = new Font("Georgia", 11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnViewStudents.ForeColor = SystemColors.ButtonHighlight;
            btnViewStudents.Location = new Point(467, 221);
            btnViewStudents.Name = "btnViewStudents";
            btnViewStudents.Size = new Size(210, 54);
            btnViewStudents.TabIndex = 1;
            btnViewStudents.Text = "View Students?";
            btnViewStudents.UseVisualStyleBackColor = false;
            btnViewStudents.Click += btnViewStudents_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.SteelBlue;
            btnExit.Font = new Font("Georgia", 11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnExit.ForeColor = SystemColors.ButtonFace;
            btnExit.Location = new Point(467, 303);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(140, 54);
            btnExit.TabIndex = 2;
            btnExit.Text = "Exit!!";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1020, 512);
            Controls.Add(btnExit);
            Controls.Add(btnViewStudents);
            Controls.Add(btnAddStudent);
            DoubleBuffered = true;
            Name = "Dashboard";
            Text = "Dashboard";
            //Load += Dashboard_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnAddStudent;
        private Button btnViewStudents;
        private Button btnExit;
    }
}