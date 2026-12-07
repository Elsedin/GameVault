using Market.Domain.Common;
using Market.Domain.Entities.Catalog;

namespace Market.Domain.Entities.Acquisition;

public class DigitalLicenseEntity : BaseEntity
{
    public int ProductId { get; set; }

    public ProductEntity? Product { get; set; }

    public int? AcquisitionId { get; set; }

    public AcquisitionEntity? Acquisition { get; set; }

    public string LicenseKey { get; set; } = string.Empty;

    public DigitalLicenseStatus Status { get; set; }

    public DateTime ReceivedAtUtc { get; set; }

    public DateTime? SoldAtUtc { get; set; }

    public string? DownloadToken { get; set; }

    public DateTime? TokenExpiresAtUtc { get; set; }

    public int DownloadCount { get; set; }

    public static class Constraints
    {
        public const int LicenseKeyMaxLength = 200;
        public const int DownloadTokenMaxLength = 200;
    }
}
