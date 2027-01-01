using Market.Application.Abstractions;
using Market.Domain.Entities.Acquisition;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Notifications;
using Market.Domain.Entities.Sales;

namespace Market.Infrastructure.Database;

public partial class DatabaseContext : DbContext, IAppDbContext
{
    public DbSet<ProductEntity> Products => Set<ProductEntity>();
    public DbSet<ProductReviewEntity> ProductReviews => Set<ProductReviewEntity>();
    public DbSet<GenreEntity> Genres => Set<GenreEntity>();
    public DbSet<ProductGenreEntity> ProductGenres => Set<ProductGenreEntity>();
    public DbSet<PublisherEntity> Publishers => Set<PublisherEntity>();
    public DbSet<DeveloperStudioEntity> DeveloperStudios => Set<DeveloperStudioEntity>();
    public DbSet<ProductStatusHistoryEntity> ProductStatusHistories => Set<ProductStatusHistoryEntity>();

    public DbSet<MarketUserEntity> Users => Set<MarketUserEntity>();
    public DbSet<RefreshTokenEntity> RefreshTokens => Set<RefreshTokenEntity>();
    public DbSet<PasswordResetTokenEntity> PasswordResetTokens => Set<PasswordResetTokenEntity>();
    public DbSet<NotificationEntity> Notifications => Set<NotificationEntity>();

    public DbSet<OrderEntity> Orders => Set<OrderEntity>();
    public DbSet<OrderItemEntity> OrderItems => Set<OrderItemEntity>();
    public DbSet<PaymentTransactionEntity> PaymentTransactions => Set<PaymentTransactionEntity>();
    public DbSet<RefundRequestEntity> RefundRequests => Set<RefundRequestEntity>();
    public DbSet<CartItemEntity> CartItems => Set<CartItemEntity>();

    public DbSet<CurrencyEntity> Currencies => Set<CurrencyEntity>();
    public DbSet<ExchangeRateEntity> ExchangeRates => Set<ExchangeRateEntity>();

    public DbSet<SupplierEntity> Suppliers => Set<SupplierEntity>();
    public DbSet<AcquisitionRequestEntity> AcquisitionRequests => Set<AcquisitionRequestEntity>();
    public DbSet<AcquisitionRequestItemEntity> AcquisitionRequestItems => Set<AcquisitionRequestItemEntity>();
    public DbSet<AcquisitionEntity> Acquisitions => Set<AcquisitionEntity>();
    public DbSet<DigitalLicenseEntity> DigitalLicenses => Set<DigitalLicenseEntity>();

    private readonly TimeProvider _clock;
    public DatabaseContext(DbContextOptions<DatabaseContext> options, TimeProvider clock) : base(options)
    {
        _clock = clock;
    }
}
