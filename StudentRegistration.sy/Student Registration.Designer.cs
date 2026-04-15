
namespace StudentRegistration.sy
{
    partial class Student_Registration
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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            FirstName = new TextBox();
            LastName = new TextBox();
            MiddleInitial = new TextBox();
            Address = new TextBox();
            textBox8 = new TextBox();
            Birthdate = new DateTimePicker();
            Gender = new ComboBox();
            Course = new ComboBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(225, 21);
            label1.Name = "label1";
            label1.Size = new Size(410, 38);
            label1.TabIndex = 0;
            label1.Text = "STUDENT REGISTRATION";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Myanmar Text", 12F, FontStyle.Bold);
            label2.Location = new Point(12, 78);
            label2.Name = "label2";
            label2.Size = new Size(95, 29);
            label2.TabIndex = 1;
            label2.Text = "First Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Myanmar Text", 12F, FontStyle.Bold);
            label3.Location = new Point(12, 116);
            label3.Name = "label3";
            label3.Size = new Size(93, 29);
            label3.TabIndex = 2;
            label3.Text = "Last Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Myanmar Text", 12F, FontStyle.Bold);
            label4.Location = new Point(12, 154);
            label4.Name = "label4";
            label4.Size = new Size(116, 29);
            label4.TabIndex = 3;
            label4.Text = "Middle Initial";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Myanmar Text", 12F, FontStyle.Bold);
            label5.Location = new Point(12, 193);
            label5.Name = "label5";
            label5.Size = new Size(84, 29);
            label5.TabIndex = 4;
            label5.Text = "Birthdate";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Myanmar Text", 12F, FontStyle.Bold);
            label6.Location = new Point(12, 227);
            label6.Name = "label6";
            label6.Size = new Size(68, 29);
            label6.TabIndex = 5;
            label6.Text = "Gender";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Myanmar Text", 12F, FontStyle.Bold);
            label7.Location = new Point(12, 261);
            label7.Name = "label7";
            label7.Size = new Size(73, 29);
            label7.TabIndex = 6;
            label7.Text = "Address";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Myanmar Text", 12F, FontStyle.Bold);
            label8.Location = new Point(12, 297);
            label8.Name = "label8";
            label8.Size = new Size(65, 29);
            label8.TabIndex = 7;
            label8.Text = "Course";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Myanmar Text", 12F, FontStyle.Bold);
            label9.Location = new Point(12, 332);
            label9.Name = "label9";
            label9.Size = new Size(47, 29);
            label9.TabIndex = 8;
            label9.Text = "Year";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Myanmar Text", 12F, FontStyle.Bold);
            label10.Location = new Point(12, 371);
            label10.Name = "label10";
            label10.Size = new Size(61, 29);
            label10.TabIndex = 9;
            label10.Text = "Image";
            // 
            // FirstName
            // 
            FirstName.Location = new Point(138, 80);
            FirstName.Name = "FirstName";
            FirstName.Size = new Size(200, 23);
            FirstName.TabIndex = 10;
            FirstName.TextChanged += textBox1_TextChanged_1;
            // 
            // LastName
            // 
            LastName.Location = new Point(138, 115);
            LastName.Name = "LastName";
            LastName.Size = new Size(200, 23);
            LastName.TabIndex = 11;
            LastName.TextChanged += LastName_TextChanged;
            // 
            // MiddleInitial
            // 
            MiddleInitial.Location = new Point(138, 156);
            MiddleInitial.Name = "MiddleInitial";
            MiddleInitial.Size = new Size(200, 23);
            MiddleInitial.TabIndex = 12;
            MiddleInitial.TextChanged += MiddleInitial_TextChanged;
            // 
            // Address
            // 
            Address.Location = new Point(138, 263);
            Address.Name = "Address";
            Address.Size = new Size(200, 23);
            Address.TabIndex = 15;
            Address.TextChanged += Address_TextChanged;
            // 
            // textBox8
            // 
            textBox8.Location = new Point(138, 334);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(200, 23);
            textBox8.TabIndex = 17;
            textBox8.TextChanged += textBox8_TextChanged;
            // 
            // Birthdate
            // 
            Birthdate.Location = new Point(138, 193);
            Birthdate.Name = "Birthdate";
            Birthdate.Size = new Size(200, 23);
            Birthdate.TabIndex = 18;
            Birthdate.ValueChanged += Birthdate_ValueChanged;
            // 
            // Gender
            // 
            Gender.FormattingEnabled = true;
            Gender.Items.AddRange(new object[] { "Male", "Female" });
            Gender.Location = new Point(138, 229);
            Gender.Name = "Gender";
            Gender.Size = new Size(200, 23);
            Gender.TabIndex = 19;
            Gender.SelectedIndexChanged += Gender_SelectedIndexChanged;
            // 
            // Course
            // 
            Course.FormattingEnabled = true;
            Course.Items.AddRange(new object[] { "BSIT (Bachelor of Science in Information Technology)", "M.E {Mechanical Engineering)", "BSED (Bachelor of Secondary Education)", "BTVTED (Bachelor in Technical-Vocational Teacher Education)" });
            Course.Location = new Point(138, 299);
            Course.Name = "Course";
            Course.Size = new Size(200, 23);
            Course.TabIndex = 20;
            Course.SelectedIndexChanged += Course_SelectedIndexChanged;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveCaption;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(138, 372);
            button1.Name = "button1";
            button1.Size = new Size(93, 23);
            button1.TabIndex = 21;
            button1.Text = "BROWSE";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.ActiveCaption;
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(618, 389);
            button2.Name = "button2";
            button2.Size = new Size(82, 29);
            button2.TabIndex = 22;
            button2.Text = "SAVE";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.ActiveCaption;
            button3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.Location = new Point(706, 389);
            button3.Name = "button3";
            button3.Size = new Size(82, 29);
            button3.TabIndex = 23;
            button3.Text = "EXIT";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(427, 104);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(111, 118);
            pictureBox1.TabIndex = 24;
            pictureBox1.TabStop = false;
            // 
            // Student_Registration
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(Course);
            Controls.Add(Gender);
            Controls.Add(Birthdate);
            Controls.Add(textBox8);
            Controls.Add(Address);
            Controls.Add(MiddleInitial);
            Controls.Add(LastName);
            Controls.Add(FirstName);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Student_Registration";
            Text = "Student_Registration";
            Load += Student_Registration_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void LastName_TextChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void MiddleInitial_TextChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void Address_TextChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void Course_SelectedIndexChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void Gender_SelectedIndexChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void Birthdate_ValueChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private TextBox FirstName;
        private TextBox LastName;
        private TextBox MiddleInitial;
        private TextBox Address;
        private TextBox textBox8;
        private DateTimePicker Birthdate;
        private ComboBox Gender;
        private ComboBox Course;
        private Button button1;
        private Button button2;
        private Button button3;
        private PictureBox pictureBox1;
    }
}