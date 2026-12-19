namespace Market.Application.Modules.Acquisition.AcquisitionRequests.Queries.GetById;

public sealed class GetAcquisitionRequestByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetAcquisitionRequestByIdQuery, GetAcquisitionRequestByIdQueryDto>
{
    public async Task<GetAcquisitionRequestByIdQueryDto> Handle(
        GetAcquisitionRequestByIdQuery request,
        CancellationToken ct)
    {
        var dto = await ctx.AcquisitionRequests
            .AsNoTracking()
            .Where(x => x.Id == request.Id)
            .Select(x => new GetAcquisitionRequestByIdQueryDto
            {
                Id = x.Id,
                RequestNumber = x.RequestNumber,
                CreatedByUserId = x.CreatedByUserId,
                CreatedByUserName = x.CreatedByUser != null
                    ? x.CreatedByUser.Firstname + " " + x.CreatedByUser.Lastname
                    : string.Empty,
                SupplierId = x.SupplierId,
                SupplierName = x.Supplier != null ? x.Supplier.Name : null,
                ProposedProductName = x.ProposedProductName,
                Description = x.Description,
                ReleaseDate = x.ReleaseDate,
                PublisherId = x.PublisherId,
                PublisherName = x.Publisher != null ? x.Publisher.Name : null,
                DeveloperStudioId = x.DeveloperStudioId,
                DeveloperStudioName = x.DeveloperStudio != null ? x.DeveloperStudio.Name : null,
                ProposedLicenseQty = x.ProposedLicenseQty,
                EstimatedCostBam = x.EstimatedCostBam,
                Status = x.Status,
                CreatedAtUtc = x.CreatedAtUtc,
                SubmittedAtUtc = x.SubmittedAtUtc,
                DecisionByUserId = x.DecisionByUserId,
                DecisionByUserName = x.DecisionByUser != null
                    ? x.DecisionByUser.Firstname + " " + x.DecisionByUser.Lastname
                    : null,
                DecisionAtUtc = x.DecisionAtUtc,
                DecisionComment = x.DecisionComment,
                Items = x.Items
                    .OrderBy(i => i.Id)
                    .Select(i => new GetAcquisitionRequestByIdQueryDtoItem
                    {
                        Id = i.Id,
                        ProductId = i.ProductId,
                        Title = i.Title,
                        Quantity = i.Quantity,
                        EstimatedUnitCostBam = i.EstimatedUnitCostBam,
                        LineEstimatedCostBam = i.LineEstimatedCostBam
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(ct);

        if (dto is null)
        {
            throw new MarketNotFoundException($"Zahtjev za nabavku (ID={request.Id}) nije pronađen.");
        }

        return dto;
    }
}
