var builder = DistributedApplication.CreateBuilder(args);

var catalogApi = builder.AddProject<Projects.Catalog_Api>("catalog-api");
var cartApi = builder.AddProject<Projects.Cart_Api>("cart-api");
var inventoryApi = builder.AddProject<Projects.Inventory_Api>("inventory-api");
var orderApi = builder.AddProject<Projects.Order_Api>("order-api");
var paymentApi = builder.AddProject<Projects.Payment_Api>("payment-api");

builder.Build().Run();
