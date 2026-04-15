using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentRegistration.sy
{
    public partial class Student_List : Form
    {
        public Student_List()
        {
            InitializeComponent();
        }

        internal void Add(Student student)
        {
            throw new NotImplementedException();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            {
                this.Hide();
            }
            STUDENT_INFORMATION f = new STUDENT_INFORMATION();
            f.Show();
        }
    }
}
