namespace StudentRegistration.sy
{
    partial class STUDENT_INFORMATION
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
            label1 = new Label();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            textBox1 = new TextBox();
            Year = new TextBox();
            label7 = new Label();
            textBox6 = new TextBox();
            button1 = new Button();
            comboBox1 = new ComboBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(182, 9);
            label1.Name = "label1";
            label1.Size = new Size(431, 42);
            label1.TabIndex = 0;
            label1.Text = "STUDENT INFORMATION";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(51, 80);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(152, 139);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft YaHei", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(268, 91);
            label2.Name = "label2";
            label2.Size = new Size(56, 21);
            label2.TabIndex = 2;
            label2.Text = "Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft YaHei", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(268, 145);
            label3.Name = "label3";
            label3.Size = new Size(40, 21);
            label3.TabIndex = 3;
            label3.Text = "Age";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft YaHei", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(268, 198);
            label4.Name = "label4";
            label4.Size = new Size(66, 21);
            label4.TabIndex = 4;
            label4.Text = "Gender";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft YaHei", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(550, 91);
            label5.Name = "label5";
            label5.Size = new Size(63, 21);
            label5.TabIndex = 5;
            label5.Text = "Course";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft YaHei", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(550, 145);
            label6.Name = "label6";
            label6.Size = new Size(44, 21);
            label6.TabIndex = 6;
            label6.Text = "Year";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(346, 89);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(171, 23);
            textBox1.TabIndex = 7;
            // 
            // Year
            // 
            Year.Location = new Point(613, 143);
            Year.Name = "Year";
            Year.Size = new Size(160, 23);
            Year.TabIndex = 11;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft YaHei", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(38, 252);
            label7.Name = "label7";
            label7.Size = new Size(70, 21);
            label7.TabIndex = 12;
            label7.Text = "Address";
            // 
            // textBox6
            // 
            textBox6.Location = new Point(114, 250);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(239, 23);
            textBox6.TabIndex = 13;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveCaption;
            button1.ForeColor = Color.Black;
            button1.Location = new Point(696, 373);
            button1.Name = "button1";
            button1.Size = new Size(81, 27);
            button1.TabIndex = 14;
            button1.Text = "EDIT";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Male", "Female" });
            comboBox1.Location = new Point(346, 196);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(85, 23);
            comboBox1.TabIndex = 15;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(613, 89);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(160, 23);
            textBox2.TabIndex = 18;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(346, 143);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(46, 23);
            textBox3.TabIndex = 19;
            // 
            // STUDENT_INFORMATION
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(785, 408);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(comboBox1);
            Controls.Add(button1);
            Controls.Add(textBox6);
            Controls.Add(label7);
            Controls.Add(Year);
            Controls.Add(textBox1);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Name = "STUDENT_INFORMATION";
            Text = "STUDENT_INFORMATION";
            Load += STUDENT_INFORMATION_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private PictureBox pictureBox1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox textBox1;
        private TextBox Year;
        private Label label7;
        private TextBox textBox6;
        private Button button1;
        private ComboBox comboBox1;
        private TextBox textBox2;
        private TextBox textBox3;
    }
}