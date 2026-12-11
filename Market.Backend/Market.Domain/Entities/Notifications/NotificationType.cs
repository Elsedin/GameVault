namespace Market.Domain.Entities.Notifications;

public enum NotificationType
{
    PaymentSucceeded = 1,
    PaymentFailed = 2,
    RefundApproved = 3,
    RefundRejected = 4,
    RefundCompleted = 5,
    AcquisitionSubmitted = 6,
    AcquisitionApproved = 7,
    AcquisitionRejected = 8,
    LowLicenseStock = 9
}
