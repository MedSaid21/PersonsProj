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
    public partial class ctrlProfile : UserControl
    {
        public delegate void ProfileClick(object sender, int studentID);
        public event ProfileClick ProfileClickDataBack;


        enum enColor {Orange=1,Red=2,Green=3,Yello=4, Purple = 5 }
        enColor randomColorEnum;
        Random randomNumber = new Random();

        string _firstName;
        string _lastName;

        public int ID {  get; set; }
        public string FirstName 
        {
            get
            {
                return this._firstName;
            }
            set
            {
                this._firstName = value;
                lbl_firstName.Text = value;
            }
        }

        public string LastName
        {
            get
            {
                return this._lastName;
            }
            set
            {
                this._lastName = value;
                lbl_lastName.Text = value;
            }
        }
        int _age;
        public int Age
        {
            get
            {
                return this._age;
            }
            set
            {
                this._age = value;
                lbl_age.Text = value.ToString();
            }
        }

        public int Width { get; set; }
        public int Height { get; set; }


        Color _color;
        public Color color
        {
            get { return this._color; }

            set
            {
                this._color = value;
                pnl_color.BackColor = value;
            }

        }
        public ctrlProfile()
        {
            InitializeComponent();
            int n = randomNumber.Next(4,10);
            switch(n)
            {
                case 1: 
                   this.color = Color.Green;
                    break;
                case 2:
                    this.color = Color.Orange;
                    break;
                case 3:
                    this.color = Color.BlueViolet;
                    break;
                case 4:
                    this.color = Color.Purple;
                    break;
                case 5:
                    this.color = Color.MediumVioletRed;
                    break;
                case 6:
                    this.color = Color.LightGoldenrodYellow;
                    break;
            }
        }

        private void ctrlProfile_Click(object sender, EventArgs e)
        {
            ProfileClickDataBack.Invoke(this, ID);
        }
    }
}
