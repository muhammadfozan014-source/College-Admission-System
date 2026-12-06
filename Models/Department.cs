using System;
using System.Collections.Generic;

namespace ITMCollege.Models
{
    public class Department
    {
        public int DepartmentID { get; set; }
        public string DepartmentName { get; set; }
        public string DepartmentDescription { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
