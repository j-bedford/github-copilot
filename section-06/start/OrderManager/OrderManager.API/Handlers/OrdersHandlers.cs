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
    public static async Task<Results<Ok<IEnumerable<OrderDto>>, ProblemHttpResult>> GetOrdersAsync(
        IOrderRepository orderRepository,
        bool includeOrderLines = false,
        int? pageNumber = null,
        int? pageSize = null)
    {
        if (pageNumber.HasValue || pageSize.HasValue)
        {
            pageNumber ??= 1;
            pageSize ??= 50;
        }

        var offset = ((long)(pageNumber ?? 1) - 1) * (pageSize ?? 0);
        if (pageNumber is < 1 || pageSize is < 1 or > 100 || offset > int.MaxValue)
        {
            return TypedResults.Problem(statusCode: StatusCodes.Status400BadRequest,
                detail: "Use a positive pageNumber, a pageSize between 1 and 100, and an offset within Int32 range.");
        }

        return TypedResults.Ok(await orderRepository.GetOrdersAsync(includeOrderLines, (int)offset, pageSize));
    }

    public static async Task<Results<NotFound, Ok<OrderDto>>> GetOrderAsync(
        IOrderRepository orderRepository,
        [FromServices] IMapper mapper,
        int orderId)
    {
        var order = await orderRepository.GetOrderAsync(orderId);

        if (order == null)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(mapper.Map<OrderDto>(order));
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
