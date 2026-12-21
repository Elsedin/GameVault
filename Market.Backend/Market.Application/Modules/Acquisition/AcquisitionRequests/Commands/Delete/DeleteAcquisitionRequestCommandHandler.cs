namespace Market.Application.Modules.Acquisition.AcquisitionRequests.Commands.Delete;

public sealed class DeleteAcquisitionRequestCommandHandler(IAppDbContext ctx)
    : IRequestHandler<DeleteAcquisitionRequestCommand, Unit>
{
    public async Task<Unit> Handle(DeleteAcquisitionRequestCommand request, CancellationToken ct)
    {
        var entity = await ctx.AcquisitionRequests
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (entity is null)
        {
            throw new MarketNotFoundException($"Zahtjev za nabavku (ID={request.Id}) nije pronađen.");
        }

        if (entity.Status != AcquisitionRequestStatus.Draft)
        {
            throw new MarketBusinessRuleException(
                "acquisitionRequest.delete.notDraft",
                $"Zahtjev {entity.RequestNumber} se može obrisati samo dok je Draft.");
        }

        ctx.AcquisitionRequests.Remove(entity);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
