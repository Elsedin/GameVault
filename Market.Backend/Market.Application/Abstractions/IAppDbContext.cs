using Market.Domain.Entities.Acquisition;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Notifications;
using Market.Domain.Entities.Sales;

namespace Market.Application.Abstractions;

public interface IAppDbContext
{
    DbSet<ProductEntity> Products { get; }
    DbSet<ProductReviewEntity> ProductReviews { get; }
    DbSet<GenreEntity> Genres { get; }
    DbSet<ProductGenreEntity> ProductGenres { get; }
    DbSet<PublisherEntity> Publishers { get; }
    DbSet<DeveloperStudioEntity> DeveloperStudios { get; }
    DbSet<ProductStatusHistoryEntity> ProductStatusHistories { get; }

    DbSet<MarketUserEntity> Users { get; }
    DbSet<RefreshTokenEntity> RefreshTokens { get; }
    DbSet<PasswordResetTokenEntity> PasswordResetTokens { get; }
    DbSet<NotificationEntity> Notifications { get; }

    DbSet<OrderEntity> Orders { get; }
    DbSet<OrderItemEntity> OrderItems { get; }
    DbSet<PaymentTransactionEntity> PaymentTransactions { get; }
    DbSet<RefundRequestEntity> RefundRequests { get; }
    DbSet<CartItemEntity> CartItems { get; }

    DbSet<CurrencyEntity> Currencies { get; }
    DbSet<ExchangeRateEntity> ExchangeRates { get; }

    DbSet<SupplierEntity> Suppliers { get; }
    DbSet<AcquisitionRequestEntity> AcquisitionRequests { get; }
    DbSet<AcquisitionRequestItemEntity> AcquisitionRequestItems { get; }
    DbSet<AcquisitionEntity> Acquisitions { get; }
    DbSet<DigitalLicenseEntity> DigitalLicenses { get; }

    Task<int> SaveChangesAsync(CancellationToken ct);
}
