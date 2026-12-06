using System;
using System.Collections.Generic;

namespace ITMCollege.Models
{
    public class Admission
    {
        public int AdmissionID { get; set; }
        public string RegistrationNumber { get; set; }
        public string StudentName { get; set; }
        public string FatherName { get; set; }
        public string MotherName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string ResidentialAddress { get; set; }
        public string PermanentAddress { get; set; }
        public string Stream { get; set; }
        public string Field { get; set; }
        public string SpecializedSubject { get; set; }
        public string OptionalSubject { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string AdmissionStatus { get; set; } // Waiting, Accepted, Rejected
        public DateTime SubmissionDate { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public int? ApprovedBy { get; set; }
        public string Remarks { get; set; }
        public bool IsActive { get; set; }
        public virtual List<PreviousEducation> PreviousEducations { get; set; }
        public virtual List<SportsDetails> SportsDetails { get; set; }
    }
}
