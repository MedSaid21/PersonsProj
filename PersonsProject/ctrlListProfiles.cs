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
    public partial class ctrlListProfiles : UserControl
    {
        public delegate void BridgeEvent(object sender, int studentID);
        public event BridgeEvent BridgeEventDataBack;
        int studentID;
        
        private void BridgeData(object sender,int  studentID)
        {
            //BridgeEventDataBack.Invoke(this,studentID);
            this.studentID = studentID;
            ctrlStudentInfo1.LoadData(studentID);
        }
        List<clsStudent> _students;
       public List<clsStudent> students
        {
            get
            {
                return _students;
            }

            set
            {
                _students = value;
                
            }
        }

        public void LoadData(List<clsStudent> students,int width , int height)
        {
            this.Width = width;
            this.Height = height;
            flowLayoutPanel1.Width=this.Width/3;
            flowLayoutPanel1.Height=this.Height;
            ctrlStudentInfo1.Width = this.Width - flowLayoutPanel1.Width;
            ctrlStudentInfo1.Height = this.Height;



            foreach (clsStudent s in students)
            {
                ctrlProfile p = new ctrlProfile();
                p.ProfileClickDataBack += BridgeData;
                p.FirstName = s.FirstName;
                p.LastName = s.LastName;
                p.Age = s.Age;
                p.ID = s.studentID;
                flowLayoutPanel1.Controls.Add(p);
            }
        }
        public ctrlListProfiles()
        {
            InitializeComponent();
            
        }
    }
}
