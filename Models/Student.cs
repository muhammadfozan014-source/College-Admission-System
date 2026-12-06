using System;

namespace ITMCollege.Models
{
    public class Student
    {
        public int StudentID { get; set; }
        public string UniqueStudentID { get; set; }
        public string StudentName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime RegistrationDate { get; set; }
        public bool IsActive { get; set; }
        public bool IsRegistered { get; set; }
    }
}
