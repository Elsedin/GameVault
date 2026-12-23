using Market.Application.Modules.Sales.PaymentTransactions.Commands.Create;
using Market.Application.Modules.Sales.PaymentTransactions.Commands.Delete;
using Market.Application.Modules.Sales.PaymentTransactions.Commands.Update;
using Market.Application.Modules.Sales.PaymentTransactions.Queries.GetById;
using Market.Application.Modules.Sales.PaymentTransactions.Queries.List;
using Market.Application.Modules.Sales.PaymentTransactions.Queries.Report;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize(Policy = PolicyNames.Admin)]
public class PaymentTransactionsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<PageResult<ListPaymentTransactionsQueryDto>> List(
        [FromQuery] ListPaymentTransactionsQuery query,
        CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("{id:int}")]
    public async Task<GetPaymentTransactionByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        return await sender.Send(new GetPaymentTransactionByIdQuery { Id = id }, ct);
    }

    [HttpGet("report")]
    public async Task<IActionResult> Report(
        [FromQuery] GetPaymentTransactionReportQuery query,
        CancellationToken ct)
    {
        var file = await sender.Send(query, ct);
        return File(file.Content, file.ContentType, file.FileName);
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create(CreatePaymentTransactionCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task Update(int id, UpdatePaymentTransactionCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
    }

    [HttpDelete("{id:int}")]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeletePaymentTransactionCommand { Id = id }, ct);
    }
}
