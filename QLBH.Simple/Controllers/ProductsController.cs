using SimpleShop.DTOs;
using SimpleShop.Models;
using SimpleShop.Services;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace SimpleShop.Controllers;

[AutoValidateAntiforgeryToken]
public class ProductsController(ProductService service) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? search, long? min, long? max)
    {
        try
        {
            CheckInput();
            return View(await service.List(search, min, max));
        }
        catch (ShopException error)
        {
            TempData["Error"] = error.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    private void CheckInput()
    {
        if (!ModelState.IsValid) throw new ShopException("Vui lòng kiểm tra dữ liệu và giới hạn số nguyên.");
    }

    private async Task<IActionResult> Submit(Func<Task<string>> action)
    {
        try
        {
            CheckInput();
            TempData["Success"] = await action();
        }
        catch (ShopException error)
        {
            TempData["Error"] = error.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public Task<IActionResult> Save(int id, ProductForm form) => Submit(async () =>
    {
        await service.Save(id, form);
        return id == 0 ? "Đã thêm sản phẩm." : "Đã cập nhật sản phẩm.";
    });

    [HttpPost]
    public Task<IActionResult> Delete(int id, byte[] version) => Submit(async () =>
    {
        await service.Delete(id, version);
        return "Đã xóa sản phẩm.";
    });

    [HttpPost]
    public Task<IActionResult> Buy(PurchaseRequest request) => Submit(async () =>
    {
        var receipt = await service.Buy(request);
        return string.Create(CultureInfo.GetCultureInfo("vi-VN"),
            $"Đã mua {receipt.Quantity} × {receipt.ProductName} · Tạm tính {receipt.Total:#,0} ₫ · Giảm {receipt.Discount:#,0.#} ₫ · Phải trả {receipt.Payable:#,0.#} ₫");
    });
}
