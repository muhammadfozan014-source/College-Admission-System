namespace ITMCollege.Models
{
    public class PreviousEducation
    {
        public int EducationID { get; set; }
        public int AdmissionID { get; set; }
        public string University { get; set; }
        public string EnrollmentNumber { get; set; }
        public string Center { get; set; }
        public string Stream { get; set; }
        public string Field { get; set; }
        public decimal MarksSecured { get; set; }
        public decimal OutOf { get; set; }
        public string ClassObtained { get; set; }
        public virtual Admission Admission { get; set; }
    }
}
