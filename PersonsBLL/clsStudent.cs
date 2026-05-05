using PersonsDAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonsBLL
{
    public class clsStudent
    {
        public int studentID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public int Age { get; set; }

        public enum enMode { AddNew , Update};

        enMode _Mode;

        public clsStudent()
        {
            _Mode = enMode.AddNew;
            studentID = -1;
            FirstName = "";
            LastName = "";
            Age = 0;
        }
        private clsStudent(int StudentID,string FirstName,string LastName,int Age)
        {
            _Mode = enMode.Update;
            this.studentID = StudentID;
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.Age = Age;
        }

        public static List<clsStudent> GetAllStudents()
        {
            DataTable dt = clsStudentData.GetAllStudents();

            List<clsStudent> students = new List<clsStudent>();

            foreach (DataRow dr in dt.Rows)
            {
              clsStudent s =  new clsStudent((int)dr["StudentID"], (string)dr["FirstName"], (string)dr["LastName"], (int)dr["Age"]);
                students.Add(s);
            }


            return students;
        }

        private bool _AddNew()
        {
            studentID = clsStudentData.AddNewStudent(FirstName, LastName,Age);

            return studentID != -1;
        }

        private bool _Update()
        {
            return clsStudentData.UpdateStudent(studentID, FirstName, LastName, Age);
        }


        public static bool DeleteStudent(int StudentID)
        {
            return clsStudentData.DeleteStudent(StudentID);
        }

        public static clsStudent FindByID(int studentID)
            {
            string FirstName = "", LastName = "";
            int Age = 0;
            if(clsStudentData.GetStudentInfoById(studentID,ref FirstName,ref LastName,ref Age))
            {
                return new clsStudent(studentID,FirstName,LastName,Age);
            }
            return null;

            }
        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_AddNew())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _Update();
            }

            return false;
        }
    }
}
