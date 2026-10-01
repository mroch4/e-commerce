var builder = DistributedApplication.CreateBuilder(args);

var rabbitmq = builder.AddRabbitMQ("RabbitMq")
    .WithLifetime(ContainerLifetime.Persistent);

// NOTE: .WaitFor(rabbitmq) is intentionally omitted below. Starting RabbitMQ requires a container
// runtime (e.g. Docker Desktop), which isn't available in every dev environment yet. Without
// .WaitFor, services still get the RabbitMQ connection string via .WithReference but no longer
// block startup waiting for the broker to become healthy — messaging publish/consume will just
// fail/retry (via Wolverine) until a broker is reachable, instead of preventing the API from
// booting at all. Re-add .WaitFor(rabbitmq) once Docker (or another container runtime) is
// guaranteed to be available, to restore the stronger startup-ordering guarantee.
var catalogApi = builder.AddProject<Projects.Catalog_Api>("catalog-api")
    .WithReference(rabbitmq);
var cartApi = builder.AddProject<Projects.Cart_Api>("cart-api")
    .WithReference(rabbitmq);
var inventoryApi = builder.AddProject<Projects.Inventory_Api>("inventory-api")
    .WithReference(rabbitmq);
var orderApi = builder.AddProject<Projects.Order_Api>("order-api")
    .WithReference(rabbitmq);
var paymentApi = builder.AddProject<Projects.Payment_Api>("payment-api")
    .WithReference(rabbitmq);
var searchApi = builder.AddProject<Projects.Search_Api>("search-api")
    .WithReference(rabbitmq);

builder.AddProject<Projects.eCommerce_Client>("client")
    .WithReference(catalogApi)
    .WithReference(cartApi)
    .WithReference(inventoryApi)
    .WithReference(orderApi)
    .WithReference(paymentApi)
    .WithReference(searchApi)
    .WithExternalHttpEndpoints();

builder.Build().Run();
