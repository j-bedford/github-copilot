using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using OrderManager.API.Entities;
using OrderManager.API.Models;
using OrderManager.API.Repositories;
using OrderManager.API.Services;
using OrderManager.API.UnitOfWork;

namespace OrderManager.API.Handlers;

public static class OrdersHandlers
{
    public static async Task<Ok<IEnumerable<OrderDto>>> GetOrdersAsync(
        IOrderRepository orderRepository,
        [FromServices] IMapper mapper,
        bool includeOrderLines = false)
    {
        var orderEntities = await orderRepository.GetOrdersAsync(includeOrderLines);

        return TypedResults.Ok(mapper.Map<IEnumerable<OrderDto>>(orderEntities));
    }

    public static async Task<Results<NotFound, Ok<OrderDto>>> GetOrderAsync(
        IOrderRepository orderRepository,
        [FromServices] IMapper mapper,
        int orderId)
    {
        var orderEntity = await orderRepository.GetOrderAsync(orderId);

        if (orderEntity == null)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(mapper.Map<OrderDto>(orderEntity));
    }

    public static async Task<CreatedAtRoute<OrderDto>> CreateOrderAsync(
        [FromServices] IMapper mapper,
        [FromServices] IDiscountService discountService,
        [FromServices] ICreateOrderWithOrderLinesUnitOfWork createOrderWithOrderLinesUnitOfWork,
        OrderWithOrderLinesForCreationDto orderWithOrderLinesForCreationDto)
    {
        var orderEntity = mapper.Map<Order>(orderWithOrderLinesForCreationDto);
        var orderLines = orderEntity.OrderLines.ToList();
        orderEntity.OrderLines.Clear();

        orderEntity = discountService.ApplyDiscount(orderEntity, 10);

        orderEntity = await createOrderWithOrderLinesUnitOfWork.ExecuteAsync(orderEntity, orderLines);

        var orderToReturn = mapper.Map<OrderDto>(orderEntity);

        return TypedResults.CreatedAtRoute(
            orderToReturn,
            "GetOrder",
            new { orderId = orderToReturn.Id });
    }
}
