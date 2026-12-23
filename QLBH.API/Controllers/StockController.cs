using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLBH.Application;
using QLBH.Domain;

[ApiController, Authorize(Roles = "Admin"), Route("api/v1/admin/stock")]
public class StockController(Products products) : ControllerBase
{
    [HttpGet]
    public Task<StockLog> History(int? productId, int page = 1) => products.History(productId, page);

    [HttpPost("{id:int}")]
    public Task<Product> Adjust(int id, StockChange input) => products.Adjust(id, input);
}
