using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Market.Domain.Entities.Catalog;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Sales;
using Market.Domain.Entities.Identity;

namespace Market.Infrastructure.Database.Seeders;

/// <summary>
/// Dynamic seeder that runs at runtime,
/// usually when the application starts (for example in Program.cs).
/// Koristi se za unos demo/test podataka koji nisu dio migracije.
/// </summary>
public static class DynamicDataSeeder
{
    /// <summary>
    /// Demo customers that own the seeded orders.
    /// </summary>
    private static readonly string[] CustomerEmails =
    [
        "nina.bijedic@email.com",
        "iris.memic@email.com",
        "azra.smajic@email.com"
    ];

    public static async Task SeedAsync(DatabaseContext context)
    {
        // The schema is not created here: DatabaseInitializer runs migrations before the seed.
        // (SQL Server) ili EnsureCreated (InMemory baza u testovima).

        await SeedUsersAsync(context);
        await SeedGenresAsync(context);
        await SeedProductsAsync(context);
        await SeedOrdersAsync(context);
    }

    private static async Task SeedGenresAsync(DatabaseContext context)
    {
        if (await context.Genres.AnyAsync())
            return;

        context.Genres.AddRange(
            new GenreEntity { Name = "Action", CreatedAtUtc = DateTime.UtcNow },
            new GenreEntity { Name = "Adventure", CreatedAtUtc = DateTime.UtcNow },
            new GenreEntity { Name = "RPG", CreatedAtUtc = DateTime.UtcNow });
        await context.SaveChangesAsync();
        Console.WriteLine("✅ Dynamic seed: genres added.");
    }

    /// <summary>
    /// Creates demo users when the database does not have them yet.
    /// Roles and IsEnabled are set explicitly (the database has no default values for them).
    /// </summary>
    private static async Task SeedUsersAsync(DatabaseContext context)
    {
        if (await context.Users.AnyAsync())
            return;

        var hasher = new PasswordHasher<MarketUserEntity>();

        var admin = new MarketUserEntity
        {
            Firstname = "Admin",
            Lastname = "Market",
            Email = "admin@market.local",
            PasswordHash = hasher.HashPassword(null!, "Admin123!"),
            Address = "Maršala Tita 1",
            City = "Sarajevo",
            IsAdmin = true,
            IsManager = false,
            IsEmployee = false,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var manager = new MarketUserEntity
        {
            Firstname = "Manager",
            Lastname = "Market",
            Email = "manager@market.local",
            PasswordHash = hasher.HashPassword(null!, "Manager123!"),
            Address = "Ferhadija 12",
            City = "Sarajevo",
            IsAdmin = false,
            IsManager = true,
            IsEmployee = false,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var employee = new MarketUserEntity
        {
            Firstname = "Employee",
            Lastname = "Market",
            Email = "employee@market.local",
            PasswordHash = hasher.HashPassword(null!, "Employee123!"),
            Address = "Kralja Tvrtka 5",
            City = "Zenica",
            IsAdmin = false,
            IsManager = false,
            IsEmployee = true,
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
            IsAdmin = false,
            IsManager = false,
            IsEmployee = true,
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
            IsManager = false,
            IsEmployee = true,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        // Demo customers for orders
        var customer1 = new MarketUserEntity
        {
            Firstname = "Nina",
            Lastname = "Bijedić",
            Email = "nina.bijedic@email.com",
            PasswordHash = hasher.HashPassword(null!, "Customer123!"),
            Address = "Bulevar Meše Selimovića 15",
            City = "Sarajevo",
            IsAdmin = false,
            IsManager = false,
            IsEmployee = false,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow.AddDays(-30)
        };

        var customer2 = new MarketUserEntity
        {
            Firstname = "Iris",
            Lastname = "Memić",
            Email = "iris.memic@email.com",
            PasswordHash = hasher.HashPassword(null!, "Customer123!"),
            Address = "Kneza Domagoja 22",
            City = "Mostar",
            IsAdmin = false,
            IsManager = false,
            IsEmployee = false,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow.AddDays(-25)
        };

        var customer3 = new MarketUserEntity
        {
            Firstname = "Azra",
            Lastname = "Smajić",
            Email = "azra.smajic@email.com",
            PasswordHash = hasher.HashPassword(null!, "Customer123!"),
            Address = "Trg slobode 4",
            City = "Tuzla",
            IsAdmin = false,
            IsManager = false,
            IsEmployee = false,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow.AddDays(-20)
        };

        context.Users.AddRange(
            admin,
            manager,
            employee,
            dummyForSwagger,
            dummyForTests,
            customer1,
            customer2,
            customer3
        );

        await context.SaveChangesAsync();
        Console.WriteLine("✅ Dynamic seed: demo users added.");
    }

    private static async Task SeedProductsAsync(DatabaseContext context)
    {
        if (await context.Products.AnyAsync())
            return;

        var products = new List<ProductEntity>
        {
            new()
            {
                Name = "Hollow Knight",
                Description = "Action adventure in a vast underground kingdom.",
                PriceBam = 29.90m,
                Status = ProductStatus.Published,
                IsPublished = true,
                AvailableLicenseCount = 100,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-12)
            },
            new()
            {
                Name = "Hades",
                Description = "Roguelike action game.",
                PriceBam = 49.90m,
                Status = ProductStatus.Published,
                IsPublished = true,
                AvailableLicenseCount = 80,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-8)
            },
            new()
            {
                Name = "Stardew Valley",
                Description = "Farming and life simulation.",
                PriceBam = 27.90m,
                Status = ProductStatus.Published,
                IsPublished = true,
                AvailableLicenseCount = 120,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-4)
            },
            new()
            {
                Name = "Unpublished Draft",
                Description = "Not available for sale.",
                PriceBam = 19.90m,
                Status = ProductStatus.Draft,
                IsPublished = false,
                AvailableLicenseCount = 0,
                CreatedAtUtc = DateTime.UtcNow
            }
        };

        context.Products.AddRange(products);
        await context.SaveChangesAsync();
        Console.WriteLine($"✅ Dynamic seed: {products.Count} products added.");
    }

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

        if (customers.Count < CustomerEmails.Length || products.Count < 2)
        {
            Console.WriteLine("⚠️  Demo customers or products not found. Skipping orders seed.");
            return;
        }

        var customer = customers.Single(c => c.Email == CustomerEmails[0]);
        var orderedAt = DateTime.UtcNow.AddDays(-3);
        var first = products[0];
        var second = products[1];

        var items = new List<OrderItemEntity>
        {
            CreateOrderItem(first, 1),
            CreateOrderItem(second, 1)
        };

        var total = items.Sum(i => i.LineTotal);
        var order = new OrderEntity
        {
            OrderNumber = "ORD-0001",
            UserId = customer.Id,
            OrderedAtUtc = orderedAt,
            PaidAtUtc = orderedAt.AddHours(1),
            Status = OrderStatusType.Paid,
            CurrencyCode = "BAM",
            ExchangeRateUsed = 1m,
            TotalAmount = total,
            TotalAmountBam = total,
            Note = "Demo digital purchase.",
            Items = items,
            CreatedAtUtc = orderedAt
        };

        context.Orders.Add(order);
        await context.SaveChangesAsync();
        Console.WriteLine("✅ Dynamic seed: 1 order added.");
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
