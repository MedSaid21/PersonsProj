using PersonsBLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PersonsProject
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //ctrlListProfiles11.LoadData(clsStudent.GetAllStudents());
            /*pnl_mainPanel.Width = this.Width-pnl_menu.Width;
            pnl_mainPanel.Height = this.Height;*/

        }

        private void listStudentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            pnl_mainPanel.Controls.Clear();
            ctrlListStudents ctrlList = new ctrlListStudents();
            ctrlList.LoadListStudent(clsStudent.GetAllStudents());
            ctrlList.Anchor = AnchorStyles.Left | AnchorStyles.Top ;
            ctrlList.Dock = DockStyle.Fill;
            pnl_mainPanel.Controls.Add(ctrlList);

        }

        private void filterStudentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            pnl_mainPanel.Controls.Clear();
            //pnl_mainPanel.Dock = DockStyle.Fill;

            Panel p1 = new Panel();
            p1.Dock = DockStyle.Top;
            p1.BackColor = Color.Aqua;

            //pnl_mainPanel.Controls.Clear();
            pnl_mainPanel.Controls.Add(p1);
        }

        private void listProfilesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            /*pnl_mainPanel.Controls.Clear();
            List<clsStudent> students = clsStudent.GetAllStudents();
            foreach (clsStudent student in students)
            {
                ctrlProfile p = new ctrlProfile();
                p.FirstName = student.FirstName;
                p.LastName = student.LastName;
                p.Age = student.Age;
                pnl_mainPanel.Controls.Add(p);
            }*/
            pnl_mainPanel.Controls.Clear();
            ctrlListProfiles p = new ctrlListProfiles();
            p.LoadData(clsStudent.GetAllStudents(), pnl_mainPanel.Width, pnl_mainPanel.Height);
            pnl_mainPanel.Controls.Add(p);
            p.Height = pnl_mainPanel.Height;

        }

        private void ctrlListProfiles11_Load(object sender, EventArgs e)
        {

        }

        private void btn_left_Click(object sender, EventArgs e)
        {

            // pnl_object.Location = new Point(pnl_object.Location.X + 10, pnl_object.Location.Y);
            //pnl_object.Left = 99;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //pnl_object.Location = new Point(pnl_object.Location.X - 10, pnl_object.Location.Y);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //pnl_object.Location = new Point(pnl_object.Location.X , pnl_object.Location.Y-10);

        }

        private void button3_Click(object sender, EventArgs e)
        {
           // pnl_object.Location = new Point(pnl_object.Location.X, pnl_object.Location.Y + 10);

        }
    }
}
