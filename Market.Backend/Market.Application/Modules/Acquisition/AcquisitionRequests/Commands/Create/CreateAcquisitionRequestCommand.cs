namespace Market.Application.Modules.Acquisition.AcquisitionRequests.Commands.Create;

public sealed class CreateAcquisitionRequestCommand : IRequest<int>
{
    public required string ProposedProductName { get; set; }

    public string? Description { get; set; }

    public DateTime? ReleaseDate { get; set; }

    public int? PublisherId { get; set; }

    public int? DeveloperStudioId { get; set; }

    public int? SupplierId { get; set; }

    public int ProposedLicenseQty { get; set; }

    public decimal EstimatedCostBam { get; set; }

    public List<CreateAcquisitionRequestCommandItem> Items { get; set; } = [];
}

public sealed class CreateAcquisitionRequestCommandItem
{
    public int? ProductId { get; set; }

    public required string Title { get; set; }

    public int Quantity { get; set; }

    public decimal EstimatedUnitCostBam { get; set; }
}
