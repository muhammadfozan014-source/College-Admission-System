using ITMCollege.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace ITMCollege.DataAccess
{
    public class StudentRepository
    {
        public static bool RegisterStudent(string uniqueStudentID, string studentName, string email, string phone)
        {
            // Check if student already exists
            string checkQuery = "SELECT COUNT(*) FROM Student WHERE UniqueStudentID = @UniqueStudentID";
            object result = DatabaseConnection.ExecuteScalar(checkQuery, 
                new SqlParameter("@UniqueStudentID", uniqueStudentID));

            if ((int)result > 0)
            {
                throw new Exception("Student with this ID already exists!");
            }

            string query = @"INSERT INTO Student (UniqueStudentID, StudentName, Email, Phone, RegistrationDate, IsRegistered, IsActive)
                           VALUES (@UniqueStudentID, @StudentName, @Email, @Phone, @RegistrationDate, 1, 1)";

            return DatabaseConnection.ExecuteNonQuery(query,
                new SqlParameter("@UniqueStudentID", uniqueStudentID),
                new SqlParameter("@StudentName", studentName),
                new SqlParameter("@Email", email),
                new SqlParameter("@Phone", phone),
                new SqlParameter("@RegistrationDate", DateTime.Now));
        }

        public static Student GetStudentByID(string uniqueStudentID)
        {
            string query = "SELECT * FROM Student WHERE UniqueStudentID = @UniqueStudentID AND IsActive = 1";
            DataTable dt = DatabaseConnection.ExecuteQuery(query,
                new SqlParameter("@UniqueStudentID", uniqueStudentID));

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new Student
                {
                    StudentID = (int)row["StudentID"],
                    UniqueStudentID = row["UniqueStudentID"].ToString(),
                    StudentName = row["StudentName"].ToString(),
                    Email = row["Email"].ToString(),
                    Phone = row["Phone"].ToString(),
                    RegistrationDate = (DateTime)row["RegistrationDate"],
                    IsActive = (bool)row["IsActive"],
                    IsRegistered = (bool)row["IsRegistered"]
                };
            }

            return null;
        }

        public static List<Student> GetAllStudents()
        {
            List<Student> students = new List<Student>();
            string query = "SELECT * FROM Student WHERE IsActive = 1 ORDER BY RegistrationDate DESC";
            DataTable dt = DatabaseConnection.ExecuteQuery(query);

            foreach (DataRow row in dt.Rows)
            {
                students.Add(new Student
                {
                    StudentID = (int)row["StudentID"],
                    UniqueStudentID = row["UniqueStudentID"].ToString(),
                    StudentName = row["StudentName"].ToString(),
                    Email = row["Email"].ToString(),
                    Phone = row["Phone"].ToString(),
                    RegistrationDate = (DateTime)row["RegistrationDate"],
                    IsActive = (bool)row["IsActive"],
                    IsRegistered = (bool)row["IsRegistered"]
                });
            }

            return students;
        }
    }
}
