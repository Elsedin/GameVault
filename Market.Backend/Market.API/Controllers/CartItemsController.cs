using Market.Application.Modules.Sales.CartItems.Commands.Add;
using Market.Application.Modules.Sales.CartItems.Commands.Delete;
using Market.Application.Modules.Sales.CartItems.Commands.MoveToCart;
using Market.Application.Modules.Sales.CartItems.Commands.SaveForLater;
using Market.Application.Modules.Sales.CartItems.Commands.Update;
using Market.Application.Modules.Sales.CartItems.Queries.List;
using Market.Application.Modules.Sales.CartItems.Queries.ListSaved;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class CartItemsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<List<ListCartItemsQueryDto>> List(CancellationToken ct)
    {
        return await sender.Send(new ListCartItemsQuery(), ct);
    }

    [HttpGet("saved")]
    public async Task<List<ListCartItemsQueryDto>> ListSaved(CancellationToken ct)
    {
        return await sender.Send(new ListSavedCartItemsQuery(), ct);
    }

    [HttpPost]
    public async Task<ActionResult<int>> Add(AddCartItemCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);
        return Created("/CartItems", new { id });
    }

    [HttpPut("{id:int}")]
    public async Task Update(int id, UpdateCartItemCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
    }

    [HttpPut("{id:int}/save-for-later")]
    public async Task SaveForLater(int id, CancellationToken ct)
    {
        await sender.Send(new SaveCartItemForLaterCommand { Id = id }, ct);
    }

    [HttpPut("{id:int}/move-to-cart")]
    public async Task MoveToCart(int id, CancellationToken ct)
    {
        await sender.Send(new MoveCartItemToCartCommand { Id = id }, ct);
    }

    [HttpDelete("{id:int}")]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteCartItemCommand { Id = id }, ct);
    }
}
