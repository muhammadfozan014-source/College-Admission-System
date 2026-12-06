using System;

namespace ITMCollege.Models
{
    public class Admin
    {
        public int AdminID { get; set; }
        public string AdminEmail { get; set; }
        public string AdminPassword { get; set; }
        public string AdminName { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
