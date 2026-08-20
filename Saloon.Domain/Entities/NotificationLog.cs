//using Saloon.Domain.Enums;


//namespace Saloon.Domain.Entities
//{
//    public class NotificationLog
//    {
//        public Guid id {  get; set; } = Guid.NewGuid();
//        public Guid? userId { get; set; }
//        public Guid? AppointmentId { get; set; }
//        public string Destination { get; set; } = default;
//        public string? Subject { get; set; }
//        public string Body { get; set; } = default;
//        public string? CancellationResaon { get; set; }
//        public int RetryCount { get; set; }
//        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
//        public DateTime? SentAt { get; set; }
//        public NotificationChannel Channel { get; set; }
//        public NotificationType Type { get; set; }
//        public NotificationStatus Status { get; set; } = NotificationStatus.Pending;
//    }
//}
