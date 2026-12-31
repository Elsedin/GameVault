using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.RefundRequests;

public static class RefundRules
{
    public const int RequestWindowDays = 14;

    public static bool IsWithinRequestWindow(DateTime paidAtUtc, DateTime nowUtc)
        => nowUtc <= paidAtUtc.AddDays(RequestWindowDays);

    public static bool BlocksNewRequest(RefundRequestStatus status)
        => status is RefundRequestStatus.Pending
            or RefundRequestStatus.Approved
            or RefundRequestStatus.Completed;

    public static bool CanReview(RefundRequestStatus status)
        => status == RefundRequestStatus.Pending;
}
