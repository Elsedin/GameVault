namespace Market.Domain.Entities.Catalog;

/// <summary>
/// Lifecycle of a digital game in the catalog.
/// </summary>
public enum ProductStatus
{
    Draft = 1,
    PendingApproval = 2,
    Published = 3,
    Suspended = 4,
    Withdrawn = 5
}
