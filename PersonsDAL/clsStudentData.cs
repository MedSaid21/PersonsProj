using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonsDAL
{
    public class clsStudentData
    {
        public static int AddNewStudent(string FirstName, string LastName,int Age)
        {
            int studentID = -1;
            SqlConnection connection = new SqlConnection(clsSeattingData.ConnectionString);
            string query = "insert into students(firstname,lastName,age)" +
                "values(@firstname,@lastName,@age) SELECT SCOPE_IDENTITY();";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@firstname", FirstName);
            cmd.Parameters.AddWithValue("@lastName", LastName);
            cmd.Parameters.AddWithValue("@age", Age);

            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();
                if (result!=null && int.TryParse(result.ToString(), out int insertedID))
                {
                    studentID = insertedID;
                }
            }
            catch (Exception ex) { connection.Close(); }
            finally { connection.Close(); }
            return studentID;

        }


        public static DataTable GetAllStudents()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(clsSeattingData.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_getAllStudents", connection)) 
                {
                    command.CommandType = CommandType.StoredProcedure;

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                dt.Load(reader);
                            }
                            reader.Close();
                        }
                            
                    }
                    catch (Exception ex) { connection.Close(); }
                    finally { connection.Close(); }
                }
            }

                

           
            return dt;

            
             
        }

        public static bool UpdateStudent(int studentID , string FirstName, string LastName,int Age)
        {
            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(clsSeattingData.ConnectionString))
            {
                using (SqlCommand commad = new SqlCommand("sp_updateStudent", connection))
                {
                    commad.CommandType = CommandType.StoredProcedure;
                    commad.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentID;
                    commad.Parameters.Add("@FirstName", SqlDbType.NVarChar, 20).Value = FirstName;
                    commad.Parameters.Add("@LastName", SqlDbType.NVarChar, 20).Value = LastName;
                    commad.Parameters.Add("@Age", SqlDbType.Int).Value=Age;

                    try
                    {
                        connection.Open();
                        rowsAffected = commad.ExecuteNonQuery();

                    }catch(Exception ex)
                        {
                    }
                   

                }
            }
            return rowsAffected > 0;

        }


        public static bool GetStudentInfoById(int studentID,ref string FirstName , ref string LastName , ref int Age)
        {
            bool isFound=false;
            using (SqlConnection connection = new SqlConnection(clsSeattingData.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_GetStudentInfoById", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentID;
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                isFound = true;
                                FirstName = (string)reader["FirstName"];
                                LastName = (string)reader["LastName"];
                                Age = (int)reader["Age"];

                            }
                        }
                    }
                    catch (Exception ex) { }
                }
            }
            return isFound;
        }


        public static bool DeleteStudent(int studentID)
        {
            int rowsAffected = 0;
            using (SqlConnection connection = new SqlConnection(clsSeattingData.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_deleteStudentById", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("@StudentID",SqlDbType.Int).Value = studentID;
                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }catch (Exception ex) { }
                }
            }

            return rowsAffected > 0;
        }

    }
}
