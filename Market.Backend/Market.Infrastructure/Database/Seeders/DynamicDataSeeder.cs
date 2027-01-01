using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Market.Domain.Entities.Catalog;
using Market.Domain.Entities.Sales;
using Market.Domain.Entities.Identity;

namespace Market.Infrastructure.Database.Seeders;

/// <summary>
/// Runtime demo data for Development and Testing (not part of migrations).
/// Seeds only GameVault catalog/sales basics — no payments, refunds, acquisitions, or licenses.
/// </summary>
public static class DynamicDataSeeder
{
    private static readonly string[] CustomerEmails =
    [
        "nina.bijedic@email.com",
        "iris.memic@email.com",
        "azra.smajic@email.com"
    ];

    public static async Task SeedAsync(DatabaseContext context)
    {
        await SeedUsersAsync(context);
        await SeedPublishersAndStudiosAsync(context);
        await SeedGenresAsync(context);
        await SeedProductsAsync(context);
        await EnsureDemoProductCoversAsync(context);
        await SeedOrdersAsync(context);
    }

    /// <summary>
    /// Demo accounts from README: admins and customers only (no manager/employee).
    /// </summary>
    private static async Task SeedUsersAsync(DatabaseContext context)
    {
        if (await context.Users.AnyAsync())
            return;

        var hasher = new PasswordHasher<MarketUserEntity>();

        // GameVault roles: admin or customer only (no manager/employee).
        var admin = new MarketUserEntity
        {
            Firstname = "Admin",
            Lastname = "GameVault",
            Email = "admin@market.local",
            PasswordHash = hasher.HashPassword(null!, "Admin123!"),
            Address = "Maršala Tita 1",
            City = "Sarajevo",
            IsAdmin = true,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var dummyForSwagger = new MarketUserEntity
        {
            Firstname = "Swagger",
            Lastname = "Demo",
            Email = "string",
            PasswordHash = hasher.HashPassword(null!, "string"),
            Address = "Zmaja od Bosne 8",
            City = "Sarajevo",
            IsAdmin = true,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var dummyForTests = new MarketUserEntity
        {
            Firstname = "Test",
            Lastname = "User",
            Email = "test",
            PasswordHash = hasher.HashPassword(null!, "test123"),
            Address = "Titova 3",
            City = "Tuzla",
            IsAdmin = false,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var customer1 = new MarketUserEntity
        {
            Firstname = "Nina",
            Lastname = "Bijediæ",
            Email = "nina.bijedic@email.com",
            PasswordHash = hasher.HashPassword(null!, "Customer123!"),
            Address = "Bulevar Meše Selimoviæa 15",
            City = "Sarajevo",
            IsAdmin = false,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow.AddDays(-30)
        };

        var customer2 = new MarketUserEntity
        {
            Firstname = "Iris",
            Lastname = "Memiæ",
            Email = "iris.memic@email.com",
            PasswordHash = hasher.HashPassword(null!, "Customer123!"),
            Address = "Kneza Domagoja 22",
            City = "Mostar",
            IsAdmin = false,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow.AddDays(-25)
        };

        var customer3 = new MarketUserEntity
        {
            Firstname = "Azra",
            Lastname = "Smajiæ",
            Email = "azra.smajic@email.com",
            PasswordHash = hasher.HashPassword(null!, "Customer123!"),
            Address = "Trg slobode 4",
            City = "Tuzla",
            IsAdmin = false,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow.AddDays(-20)
        };

        context.Users.AddRange(
            admin,
            dummyForSwagger,
            dummyForTests,
            customer1,
            customer2,
            customer3);

        await context.SaveChangesAsync();
        Console.WriteLine("? Dynamic seed: demo users added.");
    }

    private static async Task SeedPublishersAndStudiosAsync(DatabaseContext context)
    {
        if (await context.Publishers.AnyAsync() || await context.DeveloperStudios.AnyAsync())
            return;

        context.Publishers.AddRange(
            new PublisherEntity
            {
                Name = "Team Cherry",
                Country = "Australia",
                Website = "https://www.teamcherry.com.au",
                IsEnabled = true,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-40)
            },
            new PublisherEntity
            {
                Name = "Supergiant Games",
                Country = "USA",
                Website = "https://www.supergiantgames.com",
                IsEnabled = true,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-40)
            },
            new PublisherEntity
            {
                Name = "FromSoftware",
                Country = "Japan",
                IsEnabled = true,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-40)
            });

        context.DeveloperStudios.AddRange(
            new DeveloperStudioEntity
            {
                Name = "Team Cherry",
                Country = "Australia",
                IsEnabled = true,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-40)
            },
            new DeveloperStudioEntity
            {
                Name = "Supergiant Games",
                Country = "USA",
                IsEnabled = true,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-40)
            },
            new DeveloperStudioEntity
            {
                Name = "CD PROJEKT RED",
                Country = "Poland",
                IsEnabled = true,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-40)
            });

        await context.SaveChangesAsync();
        Console.WriteLine("? Dynamic seed: publishers and studios added.");
    }

    /// <summary>
    /// Landing "Browse by Category" tiles: Action, RPG, Strategy, Racing, Adventure, Indie.
    /// </summary>
    private static async Task SeedGenresAsync(DatabaseContext context)
    {
        if (await context.Genres.AnyAsync())
            return;

        context.Genres.AddRange(
            new GenreEntity { Name = "Action", CreatedAtUtc = DateTime.UtcNow },
            new GenreEntity { Name = "RPG", CreatedAtUtc = DateTime.UtcNow },
            new GenreEntity { Name = "Strategy", CreatedAtUtc = DateTime.UtcNow },
            new GenreEntity { Name = "Racing", CreatedAtUtc = DateTime.UtcNow },
            new GenreEntity { Name = "Adventure", CreatedAtUtc = DateTime.UtcNow },
            new GenreEntity { Name = "Indie", CreatedAtUtc = DateTime.UtcNow });

        await context.SaveChangesAsync();
        Console.WriteLine("? Dynamic seed: genres added.");
    }

    /// <summary>
    /// Five published games for the store landing + one draft (not for sale).
    /// </summary>
    private static async Task SeedProductsAsync(DatabaseContext context)
    {
        if (await context.Products.AnyAsync())
            return;

        var publishers = await context.Publishers.OrderBy(p => p.Id).ToListAsync();
        var studios = await context.DeveloperStudios.OrderBy(s => s.Id).ToListAsync();
        var genres = await context.Genres.ToDictionaryAsync(g => g.Name, g => g.Id);

        if (publishers.Count < 3 || studios.Count < 3 || genres.Count < 6)
        {
            Console.WriteLine("??  Publishers, studios, or genres missing. Skipping products seed.");
            return;
        }

        var now = DateTime.UtcNow;

        var hollowKnight = new ProductEntity
        {
            Name = "Hollow Knight",
            Description = "Action adventure in a vast underground kingdom.",
            ReleaseDate = new DateTime(2017, 2, 24, 0, 0, 0, DateTimeKind.Utc),
            PublisherId = publishers[0].Id,
            DeveloperStudioId = studios[0].Id,
            PriceBam = 29.90m,
            Status = ProductStatus.Published,
            IsPublished = true,
            AvailableLicenseCount = 100,
            CoverImagePath = "/demo/products/hollow-knight.png",
            CreatedAtUtc = now.AddDays(-12)
        };

        var hades = new ProductEntity
        {
            Name = "Hades",
            Description = "Roguelike action game from the Underworld.",
            ReleaseDate = new DateTime(2020, 9, 17, 0, 0, 0, DateTimeKind.Utc),
            PublisherId = publishers[1].Id,
            DeveloperStudioId = studios[1].Id,
            PriceBam = 49.90m,
            Status = ProductStatus.Published,
            IsPublished = true,
            AvailableLicenseCount = 80,
            CoverImagePath = "/demo/products/hades.png",
            CreatedAtUtc = now.AddDays(-10)
        };

        var eldenRing = new ProductEntity
        {
            Name = "Elden Ring",
            Description = "Open-world action RPG.",
            ReleaseDate = new DateTime(2022, 2, 25, 0, 0, 0, DateTimeKind.Utc),
            PublisherId = publishers[2].Id,
            DeveloperStudioId = studios[0].Id,
            PriceBam = 119.90m,
            Status = ProductStatus.Published,
            IsPublished = true,
            AvailableLicenseCount = 60,
            CoverImagePath = "/demo/products/elden-ring.png",
            CreatedAtUtc = now.AddDays(-8)
        };

        var cyberpunk = new ProductEntity
        {
            Name = "Cyberpunk 2077",
            Description = "Open-world RPG in Night City.",
            ReleaseDate = new DateTime(2020, 12, 10, 0, 0, 0, DateTimeKind.Utc),
            PublisherId = publishers[1].Id,
            DeveloperStudioId = studios[2].Id,
            PriceBam = 99.90m,
            Status = ProductStatus.Published,
            IsPublished = true,
            AvailableLicenseCount = 70,
            CoverImagePath = "/demo/products/cyberpunk-2077.png",
            CreatedAtUtc = now.AddDays(-6)
        };

        var stardew = new ProductEntity
        {
            Name = "Stardew Valley",
            Description = "Farming and life simulation.",
            ReleaseDate = new DateTime(2016, 2, 26, 0, 0, 0, DateTimeKind.Utc),
            PublisherId = publishers[0].Id,
            DeveloperStudioId = studios[0].Id,
            PriceBam = 27.90m,
            Status = ProductStatus.Published,
            IsPublished = true,
            AvailableLicenseCount = 120,
            CoverImagePath = "/demo/products/stardew-valley.png",
            CreatedAtUtc = now.AddDays(-4)
        };

        var draft = new ProductEntity
        {
            Name = "Unpublished Draft",
            Description = "Not available for sale — Adel lifecycle demo.",
            PriceBam = 19.90m,
            Status = ProductStatus.Draft,
            IsPublished = false,
            AvailableLicenseCount = 0,
            CreatedAtUtc = now
        };

        context.Products.AddRange(hollowKnight, hades, eldenRing, cyberpunk, stardew, draft);
        await context.SaveChangesAsync();

        context.ProductGenres.AddRange(
            new ProductGenreEntity { ProductId = hollowKnight.Id, GenreId = genres["Action"] },
            new ProductGenreEntity { ProductId = hollowKnight.Id, GenreId = genres["Adventure"] },
            new ProductGenreEntity { ProductId = hollowKnight.Id, GenreId = genres["Indie"] },
            new ProductGenreEntity { ProductId = hades.Id, GenreId = genres["Action"] },
            new ProductGenreEntity { ProductId = hades.Id, GenreId = genres["Indie"] },
            new ProductGenreEntity { ProductId = eldenRing.Id, GenreId = genres["Action"] },
            new ProductGenreEntity { ProductId = eldenRing.Id, GenreId = genres["RPG"] },
            new ProductGenreEntity { ProductId = cyberpunk.Id, GenreId = genres["RPG"] },
            new ProductGenreEntity { ProductId = cyberpunk.Id, GenreId = genres["Action"] },
            new ProductGenreEntity { ProductId = stardew.Id, GenreId = genres["Indie"] },
            new ProductGenreEntity { ProductId = stardew.Id, GenreId = genres["Adventure"] },
            new ProductGenreEntity { ProductId = draft.Id, GenreId = genres["Strategy"] });

        await context.SaveChangesAsync();
        Console.WriteLine("? Dynamic seed: 5 published products, 1 draft, genre links added.");
    }

    /// <summary>
    /// Existing demo databases were seeded before cover images existed.
    /// Fill a cover only when the product still has none, so an admin upload is kept.
    /// </summary>
    private static async Task EnsureDemoProductCoversAsync(DatabaseContext context)
    {
        var covers = new Dictionary<string, string>
        {
            ["Hollow Knight"] = "/demo/products/hollow-knight.png",
            ["Hades"] = "/demo/products/hades.png",
            ["Elden Ring"] = "/demo/products/elden-ring.png",
            ["Cyberpunk 2077"] = "/demo/products/cyberpunk-2077.png",
            ["Stardew Valley"] = "/demo/products/stardew-valley.png"
        };

        var names = covers.Keys.ToList();
        var products = await context.Products
            .Where(p => names.Contains(p.Name) && p.CoverImagePath == null)
            .ToListAsync();

        if (products.Count == 0)
            return;

        foreach (var product in products)
            product.CoverImagePath = covers[product.Name];

        await context.SaveChangesAsync();
        Console.WriteLine($"? Dynamic seed: cover images set for {products.Count} demo products.");
    }

    /// <summary>
    /// One paid and one pending order so admin/client lists are not empty.
    /// </summary>
    private static async Task SeedOrdersAsync(DatabaseContext context)
    {
        if (await context.Orders.AnyAsync())
            return;

        var customers = await context.Users
            .Where(u => CustomerEmails.Contains(u.Email))
            .ToListAsync();

        var products = await context.Products
            .Where(p => p.IsPublished)
            .OrderBy(p => p.Id)
            .ToListAsync();

        if (customers.Count < 2 || products.Count < 3)
        {
            Console.WriteLine("??  Demo customers or products not found. Skipping orders seed.");
            return;
        }

        var nina = customers.Single(c => c.Email == CustomerEmails[0]);
        var iris = customers.Single(c => c.Email == CustomerEmails[1]);

        var paidAt = DateTime.UtcNow.AddDays(-3);
        var paidItems = new List<OrderItemEntity>
        {
            CreateOrderItem(products[0], 1),
            CreateOrderItem(products[1], 1)
        };
        var paidTotal = paidItems.Sum(i => i.LineTotal);

        var paidOrder = new OrderEntity
        {
            OrderNumber = "ORD-0001",
            UserId = nina.Id,
            OrderedAtUtc = paidAt,
            PaidAtUtc = paidAt.AddHours(1),
            Status = OrderStatusType.Paid,
            CurrencyCode = "BAM",
            ExchangeRateUsed = 1m,
            TotalAmount = paidTotal,
            TotalAmountBam = paidTotal,
            Note = "Demo digital purchase (BAM).",
            Items = paidItems,
            CreatedAtUtc = paidAt
        };

        var pendingAt = DateTime.UtcNow.AddDays(-1);
        var pendingItems = new List<OrderItemEntity>
        {
            CreateOrderItem(products[2], 1)
        };
        var pendingTotalBam = pendingItems.Sum(i => i.LineTotal);
        // EUR demo line: rate stored on the order (BAM is base).
        const decimal eurRate = 0.51m;
        var pendingTotalEur = Math.Round(pendingTotalBam * eurRate, 2, MidpointRounding.AwayFromZero);

        var pendingOrder = new OrderEntity
        {
            OrderNumber = "ORD-0002",
            UserId = iris.Id,
            OrderedAtUtc = pendingAt,
            PaidAtUtc = null,
            Status = OrderStatusType.PendingPayment,
            CurrencyCode = "EUR",
            ExchangeRateUsed = eurRate,
            TotalAmount = pendingTotalEur,
            TotalAmountBam = pendingTotalBam,
            Note = "Demo checkout waiting for payment (EUR).",
            Items = pendingItems,
            CreatedAtUtc = pendingAt
        };

        context.Orders.AddRange(paidOrder, pendingOrder);
        await context.SaveChangesAsync();
        Console.WriteLine("? Dynamic seed: 2 orders added (Paid + PendingPayment).");
    }

    private static OrderItemEntity CreateOrderItem(ProductEntity product, int quantity)
    {
        var lineTotal = Math.Round(product.PriceBam * quantity, 2, MidpointRounding.AwayFromZero);
        return new OrderItemEntity
        {
            ProductId = product.Id,
            ProductName = product.Name,
            Quantity = quantity,
            UnitPrice = product.PriceBam,
            LineTotal = lineTotal,
            Order = null,
            CreatedAtUtc = DateTime.UtcNow
        };
    }
}
