using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManager.API.DbContexts;
using OrderManager.API.Models;

namespace OrderManager.API.Handlers;

public static class OrderLinesHandlers
{
    public static async Task<Ok<IEnumerable<OrderLineDto>>> GetOrderLinesAsync(
        OrderManagerDbContext dbContext,
        [FromServices] IMapper mapper,
        int orderId)
    {
        var orderLineEntities = await dbContext.OrderLines
            .Include(ol => ol.Product)
            .Where(ol => ol.OrderId == orderId)
            .ToListAsync();

        return TypedResults.Ok(mapper.Map<IEnumerable<OrderLineDto>>(orderLineEntities));
    }

    public static async Task<Results<NotFound, Ok<OrderLineDto>>> GetOrderLineAsync(
        OrderManagerDbContext dbContext,
        [FromServices] IMapper mapper,
        int orderId,
        int orderLineId)
    {
        var orderLineEntity = await dbContext.OrderLines
            .Include(ol => ol.Product)
            .Where(ol => ol.OrderId == orderId && ol.Id == orderLineId)
            .FirstOrDefaultAsync(ol => ol.Id == orderId);

        if (orderLineEntity == null)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(mapper.Map<OrderLineDto>(orderLineEntity));
    }
}
