using System;

namespace ITMCollege.Models
{
    public class Feedback
    {
        public int FeedbackID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public int Rating { get; set; }
        public DateTime SubmissionDate { get; set; }
        public bool IsActive { get; set; }
    }
}
