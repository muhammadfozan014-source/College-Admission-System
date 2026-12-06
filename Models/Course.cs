using System;

namespace ITMCollege.Models
{
    public class Course
    {
        public int CourseID { get; set; }
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
        public int DepartmentID { get; set; }
        public string Duration { get; set; }
        public string Description { get; set; }
        public string Eligibility { get; set; }
        public DateTime CreatedDate { get; set; }
        public virtual Department Department { get; set; }
    }
}
