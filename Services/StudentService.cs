using System;
using System.Text.RegularExpressions;
using ITMCollege.Models;
using ITMCollege.DAL;

namespace ITMCollege.Services
{
    public class StudentService
    {
        private StudentRepository _studentRepository;

        public StudentService()
        {
            _studentRepository = new StudentRepository();
        }

        public class RegistrationResult
        {
            public bool Success { get; set; }
            public string Message { get; set; }
        }

        public RegistrationResult RegisterStudent(string uniqueStudentID, string studentName, string email, string phone)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(uniqueStudentID) || uniqueStudentID.Length < 5)
                    return new RegistrationResult { Success = false, Message = "Invalid Student ID format" };

                if (string.IsNullOrWhiteSpace(studentName))
                    return new RegistrationResult { Success = false, Message = "Student name is required" };

                if (!IsValidEmail(email))
                    return new RegistrationResult { Success = false, Message = "Invalid email format" };

                if (!IsValidPhone(phone))
                    return new RegistrationResult { Success = false, Message = "Phone must be 10 digits" };

                Student student = new Student
                {
                    UniqueStudentID = uniqueStudentID,
                    StudentName = studentName,
                    Email = email,
                    Phone = phone
                };

                bool registered = _studentRepository.RegisterStudent(student);
                
                return new RegistrationResult
                {
                    Success = registered,
                    Message = registered ? "Student registered successfully" : "Student ID already exists"
                };
            }
            catch (Exception ex)
            {
                return new RegistrationResult { Success = false, Message = ex.Message };
            }
        }

        public Student GetStudent(string uniqueStudentID)
        {
            try
            {
                return _studentRepository.GetStudentByID(uniqueStudentID);
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving student: " + ex.Message);
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private bool IsValidPhone(string phone)
        {
            return Regex.IsMatch(phone, @"^\d{10}$");
        }
    }
}
