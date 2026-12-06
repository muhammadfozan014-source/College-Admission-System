using System;

namespace ITMCollege.Models
{
    public class Facility
    {
        public int FacilityID { get; set; }
        public string FacilityName { get; set; }
        public string Description { get; set; }
        public int Capacity { get; set; }
        public string InchargePersonName { get; set; }
        public string InchargePhone { get; set; }
        public string ImagePath { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
    }
}
