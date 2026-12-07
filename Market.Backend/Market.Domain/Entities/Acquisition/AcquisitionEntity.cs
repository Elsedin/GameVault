using Market.Domain.Common;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Acquisition;

/// <summary>
/// The completed purchase for one approved request. <see cref="AcquisitionRequestId"/> is unique.
/// </summary>
public class AcquisitionEntity : BaseEntity
{
    public int AcquisitionRequestId { get; set; }

    public AcquisitionRequestEntity? AcquisitionRequest { get; set; }

    public int SupplierId { get; set; }

    public SupplierEntity? Supplier { get; set; }

    public DateTime AcquiredAtUtc { get; set; }

    public int RecordedByUserId { get; set; }

    public MarketUserEntity? RecordedByUser { get; set; }

    public int TotalQuantity { get; set; }

    public decimal TotalCostBam { get; set; }

    public string? CostDeviationNote { get; set; }

    public ICollection<DigitalLicenseEntity> Licenses { get; private set; } = new List<DigitalLicenseEntity>();

    public static class Constraints
    {
        public const int CostDeviationNoteMaxLength = 1000;
    }
}
