using Market.Domain.Entities.Catalog;

namespace Market.Application.Abstractions;

/// <summary>
/// Catalog search for GET /Products. SQL Server uses Full-Text Search; InMemory tests use Contains.
/// </summary>
public interface IProductCatalogSearch
{
    IQueryable<ProductEntity> Apply(IQueryable<ProductEntity> query, string searchTerm);
}
