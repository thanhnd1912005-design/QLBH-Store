using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLBH.Application;
using QLBH.Domain;

[ApiController, Authorize, Route("api/v1")]
public class ShoppingController(Shopping shopping) : ControllerBase
{
    int Customer => ((Profile)HttpContext.Items["profile"]!).Id;

    [HttpGet("cart"), Authorize(Roles = "Customer")]
    public Task<CartQuote> Cart(string? code) => shopping.Quote(Customer, code);

    [HttpPost("cart/{id:int}"), Authorize(Roles = "Customer")]
    public async Task<IActionResult> Add(int id, CartChange input)
    {
        await shopping.Change(Customer, id, input.Quantity, true);
        return NoContent();
    }

    [HttpPut("cart/{id:int}"), Authorize(Roles = "Customer")]
    public async Task<IActionResult> Set(int id, CartChange input)
    {
        await shopping.Change(Customer, id, input.Quantity);
        return NoContent();
    }

    [HttpDelete("cart/{id:int}"), Authorize(Roles = "Customer")]
    public async Task<IActionResult> Remove(int id)
    {
        await shopping.Change(Customer, id, 0);
        return NoContent();
    }

    [HttpPost("cart/checkout"), Authorize(Roles = "Customer")]
    public Task<CartQuote> Buy(Checkout input) => shopping.Place(Customer, input);

    [HttpGet("me/orders"), Authorize(Roles = "Customer")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public Task<PurchasePage> History(long? before) => shopping.History(Customer, before);
}
