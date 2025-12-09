using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bt4
{
    public partial class bt4 : Form
    {
        public bt4()
        {
            InitializeComponent();
        }
        private List<Student> add_MauData()
        {
            List<Student> students = new List<Student>
            {
                new Student (),
                new Student(),
            };
            return students;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btn_Edit_Click(object sender, EventArgs e)
        {

        }

        private void btn_delete_Click(object sender, EventArgs e)
        {

        }
    }
}
