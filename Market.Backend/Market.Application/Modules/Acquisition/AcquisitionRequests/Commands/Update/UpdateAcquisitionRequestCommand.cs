namespace Market.Application.Modules.Acquisition.AcquisitionRequests.Commands.Update;

public sealed class UpdateAcquisitionRequestCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }

    public required string ProposedProductName { get; set; }

    public string? Description { get; set; }

    public DateTime? ReleaseDate { get; set; }

    public int? PublisherId { get; set; }

    public int? DeveloperStudioId { get; set; }

    public int? SupplierId { get; set; }

    public int ProposedLicenseQty { get; set; }

    public decimal EstimatedCostBam { get; set; }

    /// <summary>Replaces the request items.</summary>
    public List<UpdateAcquisitionRequestCommandItem> Items { get; set; } = [];
}

public sealed class UpdateAcquisitionRequestCommandItem
{
    public int? ProductId { get; set; }

    public required string Title { get; set; }

    public int Quantity { get; set; }

    public decimal EstimatedUnitCostBam { get; set; }
}
