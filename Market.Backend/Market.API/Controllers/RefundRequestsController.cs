using Market.Application.Modules.Sales.RefundRequests.Commands.Approve;
using Market.Application.Modules.Sales.RefundRequests.Commands.Create;
using Market.Application.Modules.Sales.RefundRequests.Commands.Reject;
using Market.Application.Modules.Sales.RefundRequests.Queries;
using Market.Application.Modules.Sales.RefundRequests.Queries.GetForOrder;
using Market.Application.Modules.Sales.RefundRequests.Queries.List;
using Market.Application.Modules.Sales.RefundRequests.Queries.Report;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class RefundRequestsController(ISender sender) : ControllerBase
{
    /// <summary>Customer creates a full refund request for their own paid order.</summary>
    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateRefundRequestCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetForOrder), new { orderId = command.OrderId }, new { id });
    }

    /// <summary>Latest refund request for an order. Customer sees only their own order.</summary>
    [HttpGet("orders/{orderId:int}")]
    public async Task<ActionResult<RefundRequestDto>> GetForOrder(int orderId, CancellationToken ct)
    {
        var dto = await sender.Send(new GetRefundRequestForOrderQuery { OrderId = orderId }, ct);
        if (dto is null)
            return NotFound();

        return dto;
    }

    /// <summary>Admin list of refund requests.</summary>
    [HttpGet]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<PageResult<RefundRequestDto>> List([FromQuery] ListRefundRequestsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    /// <summary>Admin PDF report: one refund request by ID, or a date range.</summary>
    [HttpGet("report")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<IActionResult> Report(
        [FromQuery] GetRefundRequestReportQuery query,
        CancellationToken ct)
    {
        var file = await sender.Send(query, ct);
        return File(file.Content, file.ContentType, file.FileName);
    }

    [HttpPost("{id:int}/approve")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<RefundRequestDto> Approve(int id, CancellationToken ct)
    {
        return await sender.Send(new ApproveRefundRequestCommand { Id = id }, ct);
    }

    [HttpPost("{id:int}/reject")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Reject(int id, CancellationToken ct)
    {
        await sender.Send(new RejectRefundRequestCommand { Id = id }, ct);
    }
}
