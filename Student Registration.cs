
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace StudentRegistration.sy

{
    public partial class Student_Registration : Form
    {
        private List<Student> students;
        private readonly string filepath = @"C:\Users\Student\Downloads\StudentRegistration.sy.json";
        public Student_Registration()
        {
            InitializeComponent();
            students = new List<Student>();
            button2.Click += SAVE_Click;
            button1.Click += btnBrowse_Click;
            LoadStudents();

        }

        private void LoadStudents()
        {
            if (File.Exists(filepath))
            {
                string json = File.ReadAllText(filepath);
                Form1.Student_List = JsonSerializer.Deserialize<Student_List>(json); new List<Student>();

            }
        }

        private void SaveStudents()
        {

        }

        private void SAVE_Click(object sender, EventArgs e)
        {

            // Get the values from the text boxes
            Student student = new Student
            {
                FirstName = FirstName.Text,
                LastName = LastName.ToString(),
                MiddleInitial = MiddleInitial.Text,
                Course = Course.ToString(),
                Birthdate = Birthdate.ToString(),
                Address = Address.ToString(),
                Gender = Gender.ToString(),
                Year = textBox8.Text,
            };


            if (string.IsNullOrEmpty(FirstName.Text)) string.IsNullOrWhiteSpace(LastName.Text);
            {
                MessageBox.Show("Enter First Name and Last Name.");
                return;

            }

            byte[] imageData = null;
            if (pictureBox1.Image != null)
            {
                using (MemoryStream ms = new MemoryStream())
                {

                    pictureBox1.Image.Save(ms, ImageFormat.Jpeg);
                    imageData = ms.ToArray();
                }

            }

            Form1.Student_List.Add(student);
            SaveStudents();
            MessageBox.Show("Student information saved successfully!");
            ClearForm();

        }

        private void ClearForm()
        {
            FirstName.Text = "";
            LastName.Text = "";
            MiddleInitial.Text = "";
            Address.Text = "";
            Course.Text = "";
            Birthdate.Text = "";
            textBox8.Text = "";
            pictureBox1.Image = null;

        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                openFileDialog.Title = "Select a Student Image";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    pictureBox1.Image = Image.FromFile(openFileDialog.FileName);
                }
            }
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { }
        private void lbn6_Click(object sender, EventArgs e) { }
        private void lbn5_Click(object sender, EventArgs e) { }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e) { }
        private void btn1_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e) { }

        private void Button1_Click(object sender, EventArgs e)
        {
            {
                this.Hide();
            }
            Form1 f = new Form1();
            f.Show();
        }

        private void StudentRegistration_Load(object sender, EventArgs e)
        {

        }

        private void Student_Registration_Load(object sender, EventArgs e)
        {

        }
    }


}


            



            
        
    
