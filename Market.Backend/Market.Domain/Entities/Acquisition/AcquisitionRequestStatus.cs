namespace Market.Domain.Entities.Acquisition;

public enum AcquisitionRequestStatus
{
    Draft = 1,
    Pending = 2,
    Approved = 3,
    Rejected = 4,
    ReturnedForEdit = 5,
    Completed = 6
}
