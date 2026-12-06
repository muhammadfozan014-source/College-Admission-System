using System;
using System.Data;
using System.Data.SqlClient;
using ITMCollege.Models;

namespace ITMCollege.DAL
{
    public class StudentRepository
    {
        private DatabaseConnection _dbConnection;

        public StudentRepository()
        {
            _dbConnection = new DatabaseConnection();
        }

        public bool RegisterStudent(Student student)
        {
            try
            {
                using (SqlConnection connection = _dbConnection.GetConnection())
                {
                    connection.Open();
                    
                    // Check if student ID already exists
                    string checkQuery = "SELECT COUNT(*) FROM Student WHERE UniqueStudentID = @UniqueStudentID";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, connection);
                    checkCmd.Parameters.AddWithValue("@UniqueStudentID", student.UniqueStudentID);
                    
                    int count = (int)checkCmd.ExecuteScalar();
                    if (count > 0)
                    {
                        return false; // Student already registered
                    }

                    // Insert new student
                    string insertQuery = @"INSERT INTO Student (UniqueStudentID, StudentName, Email, Phone, RegistrationDate, IsActive, IsRegistered) 
                                          VALUES (@UniqueStudentID, @StudentName, @Email, @Phone, @RegistrationDate, @IsActive, @IsRegistered)";
                    
                    SqlCommand insertCmd = new SqlCommand(insertQuery, connection);
                    insertCmd.Parameters.AddWithValue("@UniqueStudentID", student.UniqueStudentID);
                    insertCmd.Parameters.AddWithValue("@StudentName", student.StudentName ?? "");
                    insertCmd.Parameters.AddWithValue("@Email", student.Email ?? "");
                    insertCmd.Parameters.AddWithValue("@Phone", student.Phone ?? "");
                    insertCmd.Parameters.AddWithValue("@RegistrationDate", DateTime.Now);
                    insertCmd.Parameters.AddWithValue("@IsActive", 1);
                    insertCmd.Parameters.AddWithValue("@IsRegistered", 1);

                    insertCmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error registering student: " + ex.Message);
            }
        }

        public Student GetStudentByID(string uniqueStudentID)
        {
            try
            {
                using (SqlConnection connection = _dbConnection.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT * FROM Student WHERE UniqueStudentID = @UniqueStudentID";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@UniqueStudentID", uniqueStudentID);

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        return new Student
                        {
                            StudentID = (int)reader["StudentID"],
                            UniqueStudentID = reader["UniqueStudentID"].ToString(),
                            StudentName = reader["StudentName"].ToString(),
                            Email = reader["Email"].ToString(),
                            Phone = reader["Phone"].ToString(),
                            RegistrationDate = (DateTime)reader["RegistrationDate"],
                            IsActive = (bool)reader["IsActive"],
                            IsRegistered = (bool)reader["IsRegistered"]
                        };
                    }
                    return null;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving student: " + ex.Message);
            }
        }
    }
}
