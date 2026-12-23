using Microsoft.EntityFrameworkCore;
using SimpleShop.Data;
using SimpleShop.Repositories;
using SimpleShop.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ShopDbContext>(options => options.UseSqlServer(
    builder.Configuration.GetConnectionString("Products") ??
    "Server=.;Database=QLBH_Simple;Integrated Security=true;TrustServerCertificate=true"));
builder.Services.AddScoped<ProductRepository>();
builder.Services.AddScoped<ProductService>();
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ShopDbContext>();
    await db.Database.EnsureCreatedAsync();
}
app.UseStaticFiles();
app.MapControllerRoute("default", "{controller=Products}/{action=Index}/{id?}");
app.Run();
