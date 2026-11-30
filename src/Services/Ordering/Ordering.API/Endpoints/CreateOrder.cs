using Carter;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Ordering.Application.Dtos;
using Ordering.Application.Orders.Commands.CreateOrder;

namespace Ordering.API.Endpoints;

public sealed record CreateOrderRequest(OrderDto OrderDto);

public sealed record CreateOrderResponse(Guid Id);

public class CreateOrder : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/orders", async(ISender sender,CreateOrderRequest request ) =>
        {
            var command = request.Adapt<CreateOrderCommand>();
            var res = await sender.Send(command);
            var ret = res.Adapt<CreateOrderResponse>();
            return Results.Created($"/order/{ret.Id}",res);
        }).WithName("CreateOrder")
        .Produces<CreateOrderResponse>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .WithSummary("Create Order")
        .WithDescription("Create Order");;
    }
}