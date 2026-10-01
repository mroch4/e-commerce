using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenTelemetry.Trace;
using Payment.Api.Endpoints;
using Payment.Application;
using Payment.Domain.Exceptions;
using Payment.Infrastructure;
using Payment.Infrastructure.Persistence;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

const string serviceName = "Payment.Api";

builder.AddSerilogWithTracing(serviceName);
builder.AddServiceDefaults();
builder.AddEcommerceMessaging();

builder.Services.AddOpenTelemetry()
    .WithTracing(tracing => tracing.AddEntityFrameworkCoreInstrumentation());

builder.Services.AddOpenApi();

builder.Services.AddPaymentApplication();
builder.Services.AddPaymentInfrastructure(builder.Configuration);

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

app.MapPaymentEndpoints();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PaymentDbContext>();
    db.Database.Migrate();
}

app.Run();

public partial class Program;
