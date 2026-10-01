using FluentValidation;
using Scalar.AspNetCore;
using Search.Api.Endpoints;
using Search.Application;
using Search.Application.Common.Interfaces;
using Search.Domain.Exceptions;
using Search.Infrastructure;
using Search.Infrastructure.Persistence;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

const string serviceName = "Search.Api";

builder.AddSerilogWithTracing(serviceName);
builder.AddServiceDefaults();
builder.AddEcommerceMessaging();
builder.AddEcommerceMessaging();

builder.Services.AddOpenApi();

builder.Services.AddSearchApplication();
builder.Services.AddSearchInfrastructure(builder.Configuration);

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
            DomainException domainException => (StatusCodes.Status400BadRequest, new { message = domainException.Message }),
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

app.MapSearchEndpoints();

using (var scope = app.Services.CreateScope())
{
    var connectionFactory = scope.ServiceProvider.GetRequiredService<ISearchDbConnectionFactory>();
    await SearchSchema.EnsureCreatedAsync(connectionFactory, CancellationToken.None);
}

app.Run();

public partial class Program;
