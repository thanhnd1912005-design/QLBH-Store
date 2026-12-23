using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using QLBH.Application;
using System.Text.Json.Nodes;
[ApiController, Route("api/v1/products")]
public class ProductsController(Products products) : ControllerBase
{
    [HttpGet] public async Task<IActionResult> List([FromQuery] Search search) => Ok(await products.List(search));
    [HttpGet("{id:int}")] public async Task<IActionResult> Get(int id) => Ok(await products.Get(id));
    [HttpPost, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] JsonObject input)
    {
        var p = await products.Write(null, input); return CreatedAtAction(nameof(Get), new { id = p.Id }, p);
    }
    [HttpPatch("{id:int}"), Authorize(Roles = "Admin")] public async Task<IActionResult> Update(int id, [FromBody] JsonObject input, [FromQuery] int? expectedStock) => Ok(await products.Write(id, input, expectedStock));
    [HttpDelete("{id:int}"), Authorize(Roles = "Admin")] public async Task<IActionResult> Delete(int id) { await products.Delete(id); return NoContent(); }
    [HttpGet("/api/v1/admin/dashboard"), Authorize(Roles = "Admin")] public async Task<IActionResult> Dashboard() => Ok(await products.Dashboard());
}
