using Market.Application.Abstractions;
using Market.Infrastructure.Database;

namespace Market.Infrastructure.Search;

public sealed class ProductCatalogSearch(DatabaseContext ctx) : IProductCatalogSearch
{
    public IQueryable<ProductEntity> Apply(IQueryable<ProductEntity> query, string searchTerm)
    {
        if (ctx.Database.IsSqlServer())
        {
            return ApplyFullText(query, searchTerm);
        }

        return ApplyContainsFallback(query, searchTerm);
    }

    private static IQueryable<ProductEntity> ApplyFullText(IQueryable<ProductEntity> query, string searchTerm)
    {
        var containsTerm = ToContainsPrefixTerm(searchTerm);
        if (containsTerm is null)
        {
            return query.Where(_ => false);
        }

        // Global query filters rewrite Genre/Publisher/Studio as subqueries.
        // SQL Server CONTAINS cannot run on those derived Name columns, so filters are
        // ignored here and IsDeleted is applied again on the indexed base tables.
        return query.IgnoreQueryFilters().Where(x =>
            !x.IsDeleted &&
            (EF.Functions.Contains(x.Name, containsTerm) ||
            (x.Description != null && EF.Functions.Contains(x.Description, containsTerm)) ||
            x.ProductGenres.Any(pg =>
                !pg.Genre.IsDeleted &&
                EF.Functions.Contains(pg.Genre.Name, containsTerm)) ||
            (x.Publisher != null &&
                !x.Publisher.IsDeleted &&
                EF.Functions.Contains(x.Publisher.Name, containsTerm)) ||
            (x.DeveloperStudio != null &&
                !x.DeveloperStudio.IsDeleted &&
                EF.Functions.Contains(x.DeveloperStudio.Name, containsTerm))));
    }

    private static IQueryable<ProductEntity> ApplyContainsFallback(IQueryable<ProductEntity> query, string searchTerm)
    {
        var term = searchTerm.Trim().ToLower();

        return query.Where(x =>
            x.Name.ToLower().Contains(term) ||
            (x.Description != null && x.Description.ToLower().Contains(term)) ||
            x.ProductGenres.Any(pg => pg.Genre.Name.ToLower().Contains(term)) ||
            (x.Publisher != null && x.Publisher.Name.ToLower().Contains(term)) ||
            (x.DeveloperStudio != null && x.DeveloperStudio.Name.ToLower().Contains(term)));
    }

    /// <summary>
    /// Builds a CONTAINS prefix term such as <c>"hollow*" AND "knight*"</c>.
    /// Quotes and operators are stripped so user input cannot break the full-text predicate.
    /// </summary>
    private static string? ToContainsPrefixTerm(string searchTerm)
    {
        var cleaned = new string(searchTerm
            .Where(c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c))
            .ToArray());

        var words = cleaned.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (words.Length == 0)
        {
            return null;
        }

        return string.Join(" AND ", words.Select(word => $"\"{word}*\""));
    }
}
