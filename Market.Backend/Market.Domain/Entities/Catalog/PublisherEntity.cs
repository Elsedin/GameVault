using Market.Domain.Common;

namespace Market.Domain.Entities.Catalog;

public class PublisherEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public string? Country { get; set; }

    public string? Website { get; set; }

    public string? ContactEmail { get; set; }

    public bool IsEnabled { get; set; } = true;

    public ICollection<ProductEntity> Products { get; private set; } = new List<ProductEntity>();

    public static class Constraints
    {
        public const int NameMaxLength = 200;
        public const int CountryMaxLength = 100;
        public const int WebsiteMaxLength = 300;
        public const int ContactEmailMaxLength = 200;
    }
}
