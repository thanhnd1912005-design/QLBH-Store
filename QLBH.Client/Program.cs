using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using QLBH.Client;
var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.Services.AddScoped(_ => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress + "api/v1/") });
builder.Services.AddScoped<Api>();
await builder.Build().RunAsync();
