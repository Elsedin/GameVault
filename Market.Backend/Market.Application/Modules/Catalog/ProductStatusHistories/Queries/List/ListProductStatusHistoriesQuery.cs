namespace Market.Application.Modules.Catalog.ProductStatusHistories.Queries.List;

public sealed class ListProductStatusHistoriesQuery : BasePagedQuery<ListProductStatusHistoriesQueryDto>
{
    /// <summary>Only history rows for this product. (optional)</summary>
    public int? ProductId { get; init; }

    /// <summary>Only history rows written by this user. (optional)</summary>
    public int? ChangedByUserId { get; init; }

    /// <summary>Only rows that left this status. (optional)</summary>
    public ProductStatus? FromStatus { get; init; }

    /// <summary>Only rows that entered this status. (optional)</summary>
    public ProductStatus? ToStatus { get; init; }

    /// <summary>Inclusive start date (UTC calendar day). (optional)</summary>
    public DateOnly? DateFrom { get; init; }

    /// <summary>Inclusive end date (UTC calendar day). (optional)</summary>
    public DateOnly? DateTo { get; init; }
}
