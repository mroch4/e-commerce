using eCommerce.Client.Components;
using eCommerce.Client.Services;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.AddSerilogWithTracing("Client");
builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddHttpClient<CatalogApiClient>(client =>
    client.BaseAddress = new Uri(builder.Configuration["Services:CatalogApi"] ?? "https+http://catalog-api"));
builder.Services.AddHttpClient<SearchApiClient>(client =>
    client.BaseAddress = new Uri("https+http://search-api"));
builder.Services.AddHttpClient<CartApiClient>(client =>
    client.BaseAddress = new Uri("https+http://cart-api"));
builder.Services.AddHttpClient<OrderApiClient>(client =>
    client.BaseAddress = new Uri("https+http://order-api"));
builder.Services.AddHttpClient<PaymentApiClient>(client =>
    client.BaseAddress = new Uri("https+http://payment-api"));

builder.Services.AddScoped<CartState>();

var app = builder.Build();

app.MapDefaultEndpoints();

app.UseSerilogRequestLogging();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
