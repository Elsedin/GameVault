namespace Market.Domain.Entities.Catalog;

/// <summary>
/// Link between a product and a genre. The pair is the primary key.
/// </summary>
public class ProductGenreEntity
{
    public int ProductId { get; set; }

    public ProductEntity Product { get; set; } = null!;

    public int GenreId { get; set; }

    public GenreEntity Genre { get; set; } = null!;
}
