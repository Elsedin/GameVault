using Market.Domain.Common;

namespace Market.Domain.Entities.Catalog;

/// <summary>
/// Game genre. A product can belong to more than one genre through <see cref="ProductGenreEntity"/>.
/// </summary>
public class GenreEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public ICollection<ProductGenreEntity> ProductGenres { get; private set; } = new List<ProductGenreEntity>();

    public static class Constraints
    {
        public const int NameMaxLength = 100;
    }
}
