using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManager.API.DbContexts;
using OrderManager.API.Entities;
using OrderManager.API.Models;
using OrderManager.API.Services;

namespace OrderManager.API.Handlers;

public static class OrdersHandlers
{
    public static async Task<Ok<IEnumerable<OrderDto>>> GetOrdersAsync(
        OrderManagerDbContext dbContext,
        [FromServices] IMapper mapper,
        bool includeOrderLines = false)
    {
        var orderEntities = includeOrderLines
            ? await dbContext.Orders.Include(o => o.OrderLines).ToListAsync()
            : await dbContext.Orders.ToListAsync();

        return TypedResults.Ok(mapper.Map<IEnumerable<OrderDto>>(orderEntities));
    }

    public static async Task<Results<NotFound, Ok<OrderDto>>> GetOrderAsync(
        OrderManagerDbContext dbContext,
        [FromServices] IMapper mapper,
        int orderId)
    {
        var orderEntity = await dbContext.Orders
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (orderEntity == null)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(mapper.Map<OrderDto>(orderEntity));
    }

    public static async Task<CreatedAtRoute<OrderDto>> CreateOrderAsync(
        OrderManagerDbContext dbContext,
        [FromServices] IMapper mapper,
        [FromServices] IDiscountService discountService,
        OrderWithOrderLinesForCreationDto orderWithOrderLinesForCreationDto)
    {
        var orderEntity = mapper.Map<Order>(orderWithOrderLinesForCreationDto);

        dbContext.Orders.Add(orderEntity);

        foreach (var orderLineDto in orderWithOrderLinesForCreationDto.OrderLines)
        {
            var orderLine = mapper.Map<OrderLine>(orderLineDto);
            orderLine.Order = orderEntity;
            dbContext.OrderLines.Add(orderLine);
        }

        orderEntity = discountService.ApplyDiscount(orderEntity, 10);

        await dbContext.SaveChangesAsync();

        var orderToReturn = mapper.Map<OrderDto>(orderEntity);

        return TypedResults.CreatedAtRoute(
            orderToReturn,
            "GetOrder",
            new { orderId = orderToReturn.Id });
    }
}
