
namespace Saloon.Domain.Enums
{
    public enum UserRole { Customer =1, Stylist = 2, Admin = 3 }
    public enum OtpPurpose { Login = 1, Registration = 2, MobileVerification = 3 }
    public enum OtpChannel { Email = 1, Sms = 2 }
    public enum AppointmentStatus
    {
        Pending = 1,
        Confirmed = 2,
        InProgress = 3,
        Completed = 4,
        CancelledByCustomer = 5,
        CancelledByAdmin = 6,
        NoShow = 7
    }
    public enum BookingSource { Online = 1, Walkin = 2, Phone = 3 }
    public enum DiscountType { Percentage = 1, FlatAmount = 2 }
    public enum NotificationChannel { Email = 1, Sms = 2, WhatsApp = 3, Push = 4 }
    public enum NotificationStatus { Pending = 1, Sent = 2, Failed = 3 }
    public enum NotificationType
    {
        BookingConfirmation = 1,
        CancellationConfirmation = 2,
        AppointmentReminder = 3,
        NewOffer = 4,
        OtpDelivery = 5
    }
    public enum ServiceCategoryType { Hair =1, Facial = 2, Spa = 3, Nails = 4, Waxing = 5, Other = 99 }
    public enum GalleryMediaType { BeforeAfterPhoto = 1, Photo = 2, Video = 3, TrendPost = 4 } 

}
