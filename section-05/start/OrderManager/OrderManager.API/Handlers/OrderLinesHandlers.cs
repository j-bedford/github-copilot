using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using OrderManager.API.Models;
using OrderManager.API.Repositories;

namespace OrderManager.API.Handlers;

public static class OrderLinesHandlers
{
    public static async Task<Ok<IEnumerable<OrderLineDto>>> GetOrderLinesAsync(
        IOrderLineRepository orderLineRepository,
        [FromServices] IMapper mapper,
        int orderId)
    {
        var orderLineEntities = await orderLineRepository.GetOrderLinesAsync(orderId);

        return TypedResults.Ok(mapper.Map<IEnumerable<OrderLineDto>>(orderLineEntities));
    }

    public static async Task<Results<NotFound, Ok<OrderLineDto>>> GetOrderLineAsync(
        IOrderLineRepository orderLineRepository,
        [FromServices] IMapper mapper,
        int orderId,
        int orderLineId)
    {
        var orderLineEntity = await orderLineRepository.GetOrderLineAsync(orderId, orderLineId);

        if (orderLineEntity == null)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(mapper.Map<OrderLineDto>(orderLineEntity));
    }
}
