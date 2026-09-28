using FluentValidation;
using Inventory.Application.Common.Handlers;
using Inventory.Application.InventoryItems;
using Inventory.Application.InventoryItems.Commands.AdjustStock;
using Inventory.Application.InventoryItems.Commands.CreateInventoryItem;
using Inventory.Application.InventoryItems.Commands.ReleaseReservation;
using Inventory.Application.InventoryItems.Commands.ReserveStock;
using Inventory.Application.InventoryItems.Queries.GetInventoryByProductId;
using Microsoft.Extensions.DependencyInjection;

namespace Inventory.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddInventoryApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining(typeof(DependencyInjection));

        services.AddScoped<ICommandHandler<CreateInventoryItemCommand>, CreateInventoryItemHandler>();
        services.AddScoped<ICommandHandler<AdjustStockCommand>, AdjustStockHandler>();
        services.AddScoped<ICommandHandler<ReserveStockCommand>, ReserveStockHandler>();
        services.AddScoped<ICommandHandler<ReleaseReservationCommand>, ReleaseReservationHandler>();
        services.AddScoped<IQueryHandler<GetInventoryByProductIdQuery, InventoryItemDto?>, GetInventoryByProductIdHandler>();

        return services;
    }
}
