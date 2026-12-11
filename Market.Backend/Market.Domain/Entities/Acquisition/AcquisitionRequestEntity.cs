using Market.Domain.Common;
using Market.Domain.Entities.Catalog;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Acquisition;

public class AcquisitionRequestEntity : BaseEntity
{
    public string RequestNumber { get; set; } = string.Empty;

    public int CreatedByUserId { get; set; }

    public MarketUserEntity? CreatedByUser { get; set; }

    public int? SupplierId { get; set; }

    public SupplierEntity? Supplier { get; set; }

    public string ProposedProductName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime? ReleaseDate { get; set; }

    public int? PublisherId { get; set; }

    public PublisherEntity? Publisher { get; set; }

    public int? DeveloperStudioId { get; set; }

    public DeveloperStudioEntity? DeveloperStudio { get; set; }

    public int ProposedLicenseQty { get; set; }

    public decimal EstimatedCostBam { get; set; }

    public AcquisitionRequestStatus Status { get; set; }

    public DateTime? SubmittedAtUtc { get; set; }

    public int? DecisionByUserId { get; set; }

    public MarketUserEntity? DecisionByUser { get; set; }

    public DateTime? DecisionAtUtc { get; set; }

    public string? DecisionComment { get; set; }

    public ICollection<AcquisitionRequestItemEntity> Items { get; private set; } = new List<AcquisitionRequestItemEntity>();

    public AcquisitionEntity? Acquisition { get; set; }

    public static class Constraints
    {
        public const int RequestNumberMaxLength = 30;
        public const int ProposedProductNameMaxLength = 150;
        public const int DescriptionMaxLength = 2000;
        public const int DecisionCommentMaxLength = 1000;
    }
}
