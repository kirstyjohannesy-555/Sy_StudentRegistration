namespace StudentRegistration.sy
{
    public partial class Form1 : Form
    {
        public static Student_List? Student_List { get; internal set; }

        public Form1()
        {
            InitializeComponent();
        }

        private void label2_click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                this.Hide();
            }

            Student_Registration f = new Student_Registration();
            f.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
                {
                    this.Hide();
                }

                Student_List f = new Student_List();
                f.Show();
           
        }
    }
}
