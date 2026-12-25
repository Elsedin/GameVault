namespace Market.Application.Modules.Catalog.ProductStatusHistories;

internal static class ProductStatusHistoryWriter
{
    public static ProductStatusHistoryEntity Create(
        int productId,
        ProductStatus fromStatus,
        ProductStatus toStatus,
        string? reason,
        int changedByUserId,
        DateTime changedAtUtc)
    {
        return new ProductStatusHistoryEntity
        {
            ProductId = productId,
            FromStatus = fromStatus,
            ToStatus = toStatus,
            Reason = string.IsNullOrWhiteSpace(reason) ? string.Empty : reason.Trim(),
            ChangedByUserId = changedByUserId,
            ChangedAtUtc = changedAtUtc
        };
    }
}
