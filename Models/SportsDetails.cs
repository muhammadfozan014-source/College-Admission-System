namespace ITMCollege.Models
{
    public class SportsDetails
    {
        public int SportsID { get; set; }
        public int AdmissionID { get; set; }
        public string SportName { get; set; }
        public string AchievementLevel { get; set; }
        public string Certificate { get; set; }
        public virtual Admission Admission { get; set; }
    }
}
