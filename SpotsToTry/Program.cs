using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using SpotsToTry;
using MudBlazor;
using MudBlazor.Services;
using SpotsToTry.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddMudServices();

AppContext.SetSwitch("Microsoft.AspNetCore.Components.Routing.NavLink.EnableMatchAllForQueryStringAndFragment", true);

builder.Services.AddScoped(sp => new SpotService(
    sp.GetRequiredService<HttpClient>(),
    builder.Configuration["Supabase:Url"]!.TrimEnd('/'),
    builder.Configuration["Supabase:PublishableKey"]!));

builder.Services.AddScoped(sp => new CategoryService(
    sp.GetRequiredService<HttpClient>(),
    builder.Configuration["Supabase:Url"]!.TrimEnd('/'),
    builder.Configuration["Supabase:PublishableKey"]!));

builder.Services.AddScoped(sp => new LocationService(
    sp.GetRequiredService<HttpClient>(),
    builder.Configuration["Supabase:Url"]!.TrimEnd('/'),
    builder.Configuration["Supabase:PublishableKey"]!));

await builder.Build().RunAsync();
