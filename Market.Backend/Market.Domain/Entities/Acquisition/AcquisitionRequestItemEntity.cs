using Market.Domain.Common;
using Market.Domain.Entities.Catalog;

namespace Market.Domain.Entities.Acquisition;

public class AcquisitionRequestItemEntity : BaseEntity
{
    public int AcquisitionRequestId { get; set; }

    public AcquisitionRequestEntity? AcquisitionRequest { get; set; }

    public int? ProductId { get; set; }

    public ProductEntity? Product { get; set; }

    public string Title { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal EstimatedUnitCostBam { get; set; }

    public decimal LineEstimatedCostBam { get; set; }

    public static class Constraints
    {
        public const int TitleMaxLength = 150;
    }
}
