using System;

namespace ITMCollege.Models
{
    public class Achievement
    {
        public int AchievementID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime AchievementDate { get; set; }
        public string Category { get; set; }
        public string ImagePath { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
    }
}
