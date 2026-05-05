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
    public partial class ctrlStudentInfo : UserControl
    {
        public ctrlStudentInfo()
        {
            InitializeComponent();
        }
        private void BridgeData(object sender, int studentID)
        {
            
        }
        public void LoadData(int studentID )
        {
           /* this.Width = width;
            this.Height = height;
            panel1.Width = width;
            panel1.Height = height;*/
            clsStudent s = clsStudent.FindByID(studentID); 
            lbl_firstName.Text = s.FirstName;
            lbl_lastName.Text = s.LastName;
            lbl_Age.Text=s.Age.ToString();
        }
    }
}
