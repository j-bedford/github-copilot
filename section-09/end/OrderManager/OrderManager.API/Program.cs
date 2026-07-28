using Microsoft.EntityFrameworkCore;
using OrderManager.API.DbContexts;
using OrderManager.API.Extensions;
using OrderManager.API.Repositories;
using OrderManager.API.Services;
using OrderManager.API.UnitOfWork;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddDbContext<OrderManagerDbContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("OrderManagerDB"));
});
builder.Services.AddAutoMapper(config => { },
    AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddProblemDetails();

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderLineRepository, OrderLineRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IDiscountService, DiscountService>();
builder.Services.AddScoped<IShippingService, ShippingService>();
builder.Services.AddScoped<ICreateOrderWithOrderLinesUnitOfWork, CreateOrderWithOrderLinesUnitOfWork>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.MapOpenApi();
}
else
{
    app.UseExceptionHandler();
}

app.UseHttpsRedirection();

app.RegisterOrdersEndpoints();
app.RegisterProductsEndpoints();
app.RegisterVendorsEndpoints();

app.Run();
