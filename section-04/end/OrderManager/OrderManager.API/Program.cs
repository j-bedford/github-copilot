using Microsoft.EntityFrameworkCore;
using OrderManager.API.DbContexts;
using OrderManager.API.Extensions;
using OrderManager.API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddDbContext<OrderManagerDbContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("OrderManagerDB"));
});
builder.Services.AddAutoMapper(config => { },
    AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddProblemDetails();

builder.Services.AddScoped<IDiscountService, DiscountService>();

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
