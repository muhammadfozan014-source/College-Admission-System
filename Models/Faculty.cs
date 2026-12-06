using System;

namespace ITMCollege.Models
{
    public class Faculty
    {
        public int FacultyID { get; set; }
        public string FacultyName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Qualification { get; set; }
        public int DepartmentID { get; set; }
        public string Specialization { get; set; }
        public DateTime JoiningDate { get; set; }
        public string Address { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
        public virtual Department Department { get; set; }
    }
}
