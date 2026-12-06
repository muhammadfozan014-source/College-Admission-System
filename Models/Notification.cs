using System;

namespace ITMCollege.Models
{
    public class Notification
    {
        public int NotificationID { get; set; }
        public int? StudentID { get; set; }
        public string NotificationType { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public DateTime NotificationDate { get; set; }
        public bool IsRead { get; set; }
        public virtual Student Student { get; set; }
    }
}
