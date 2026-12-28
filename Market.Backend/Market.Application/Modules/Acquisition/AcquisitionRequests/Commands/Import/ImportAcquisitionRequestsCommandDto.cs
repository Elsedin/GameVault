namespace Market.Application.Modules.Acquisition.AcquisitionRequests.Commands.Import;

public sealed class ImportAcquisitionRequestsCommandDto
{
    public required int ImportedCount { get; init; }

    public required int SkippedCount { get; init; }

    public required IReadOnlyList<ImportAcquisitionRequestRowErrorDto> Errors { get; init; }
}

public sealed class ImportAcquisitionRequestRowErrorDto
{
    public required int Row { get; init; }

    public required string Message { get; init; }
}
