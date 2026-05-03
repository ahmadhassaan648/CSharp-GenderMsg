namespace Gender_Finder
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            rbfemale = new RadioButton();
            rbmale = new RadioButton();
            label1 = new Label();
            button1 = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbfemale);
            groupBox1.Controls.Add(rbmale);
            groupBox1.Font = new Font("Segoe UI", 11F);
            groupBox1.ForeColor = Color.FromArgb(0, 0, 64);
            groupBox1.Location = new Point(239, 118);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(320, 108);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Select One Of The Following:";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // rbfemale
            // 
            rbfemale.AutoSize = true;
            rbfemale.BackColor = Color.FromArgb(255, 192, 192);
            rbfemale.ForeColor = Color.FromArgb(0, 0, 64);
            rbfemale.Location = new Point(6, 65);
            rbfemale.Name = "rbfemale";
            rbfemale.Size = new Size(108, 34);
            rbfemale.TabIndex = 1;
            rbfemale.TabStop = true;
            rbfemale.Text = "Female";
            rbfemale.UseVisualStyleBackColor = false;
            rbfemale.CheckedChanged += rbfemale_CheckedChanged;
            // 
            // rbmale
            // 
            rbmale.AutoSize = true;
            rbmale.BackColor = Color.FromArgb(128, 128, 255);
            rbmale.ForeColor = Color.FromArgb(0, 0, 64);
            rbmale.Location = new Point(6, 30);
            rbmale.Name = "rbmale";
            rbmale.Size = new Size(86, 34);
            rbmale.TabIndex = 0;
            rbmale.TabStop = true;
            rbmale.Text = "Male";
            rbmale.UseVisualStyleBackColor = false;
            rbmale.CheckedChanged += rbmale_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(286, 28);
            label1.Name = "label1";
            label1.Size = new Size(215, 32);
            label1.TabIndex = 1;
            label1.Text = "GET A SURPRISE!";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button1.Location = new Point(342, 260);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 3;
            button1.Text = "Search";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Gender Surprise";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private RadioButton rbfemale;
        private RadioButton rbmale;
        private Label label1;
        private Button button1;
    }
}
