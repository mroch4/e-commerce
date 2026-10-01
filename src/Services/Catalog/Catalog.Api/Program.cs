using Catalog.Api.Endpoints;
using Catalog.Application;
using Catalog.Infrastructure;
using Catalog.Infrastructure.Persistence;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OpenTelemetry.Trace;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

const string serviceName = "Catalog.Api";

builder.AddSerilogWithTracing(serviceName);
builder.AddServiceDefaults();
builder.AddEcommerceMessaging();

builder.Services.AddOpenTelemetry()
    .WithTracing(tracing => tracing.AddEntityFrameworkCoreInstrumentation());

builder.Services.AddOpenApi();
builder.Services.AddOutputCache();

builder.Services.AddCatalogApplication();
builder.Services.AddCatalogInfrastructure(builder.Configuration);

var app = builder.Build();

app.MapDefaultEndpoints();

app.UseSerilogRequestLogging();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var feature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>();
        var exception = feature?.Error;

        (int statusCode, object body) = exception switch
        {
            ValidationException validationException => (StatusCodes.Status400BadRequest, (object)new
            {
                errors = validationException.Errors.Select(e => new { e.PropertyName, e.ErrorMessage })
            }),
            KeyNotFoundException notFoundException => (StatusCodes.Status404NotFound, new { message = notFoundException.Message }),
            _ => (StatusCodes.Status500InternalServerError, new { message = "An unexpected error occurred." })
        };

        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(body);
    });
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseOutputCache();

app.MapProductEndpoints();
app.MapCategoryEndpoints();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
    db.Database.Migrate();

    if (app.Environment.IsDevelopment())
    {
        await CatalogDbSeeder.SeedAsync(db);
    }
}

app.Run();

public partial class Program;
