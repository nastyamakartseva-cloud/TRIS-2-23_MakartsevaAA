using System.Security.Claims;
using backend.Dtos;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/print-orders")]
[Authorize]
public class PrintOrdersController : ControllerBase
{
    private readonly IPrintOrderService _service;
    private readonly ILogger<PrintOrdersController> _logger;

    public PrintOrdersController(
        IPrintOrderService service,
        ILogger<PrintOrdersController> logger)
    {
        _service = service;
        _logger = logger;
    }

    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private bool IsPrinter =>
        User.IsInRole("Printer");

    [HttpGet]
    public async Task<ActionResult<List<PrintOrderResponse>>> GetAll()
    {
        var orders = await _service.GetAll();

        if (IsPrinter)
        {
            orders = orders
                .Where(x => x.AssigneeUserId == CurrentUserId)
                .ToList();
        }

        return Ok(orders.Select(ToResponse).ToList());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PrintOrderResponse>> GetById(int id)
    {
        var order = await _service.GetById(id);

        if (order == null)
            return NotFound();

        if (IsPrinter && order.AssigneeUserId != CurrentUserId)
            return Forbid();

        return Ok(ToResponse(order));
    }

    [HttpPost]
    [Authorize(Roles = "Manager")]
    public async Task<ActionResult<PrintOrderResponse>> Create(
        CreatePrintOrderRequest request)
    {
        try
        {
            var order = await _service.Create(
                request.Title,
                request.ProductTypeId,
                request.Description,
                CurrentUserId);

            var response = ToResponse(order);

            return CreatedAtAction(
                nameof(GetById),
                new { id = order.Id },
                response);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                "CreatePrintOrder failed; productTypeId={ProductTypeId}; error={ErrorType}",
                request.ProductTypeId,
                ex.GetType().Name);

            return Problem(
                statusCode: 500,
                title: "Внутренняя ошибка сервера",
                detail: "Не удалось создать заказ. Попробуйте позже.");
        }
    }

    [HttpPatch("{id}/assignee")]
    [Authorize(Roles = "ProductionManager")]
    public async Task<ActionResult<PrintOrderResponse>> Assign(
        int id,
        AssignPrintOrderRequest request)
    {
        var order = await _service.GetById(id);

        if (order == null)
            return NotFound("Заказ не найден.");

        var success = await _service.Assign(
            id,
            request.AssigneeUserId);

        if (!success)
            return NotFound("Печатник не найден.");

        order = await _service.GetById(id);

        return Ok(ToResponse(order!));
    }

    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Printer")]
    public async Task<ActionResult<PrintOrderResponse>> ChangeStatus(
        int id,
        ChangePrintOrderStatusRequest request)
    {
        var order = await _service.GetById(id);

        if (order == null)
            return NotFound("Заказ не найден.");

        var validStatuses = new[]
        {
            "New",
            "InProgress",
            "Closed",
            "Cancelled"
        };

        if (!validStatuses.Contains(request.Status))
            return BadRequest("Неизвестный статус заказа.");

        if (request.Status == "InProgress" &&
            order.AssigneeUserId == null)
        {
            return Conflict(
                "Нельзя начать выполнение без назначенного исполнителя.");
        }

        if (order.AssigneeUserId != CurrentUserId)
            return Forbid();

        var allowedTransitions = new Dictionary<string, string[]>
        {
            ["New"] = new[] { "InProgress", "Cancelled" },
            ["InProgress"] = new[] { "Closed", "Cancelled" }
        };

        if (!allowedTransitions.TryGetValue(
                order.Status, out var nextStatuses) ||
            !nextStatuses.Contains(request.Status))
        {
            return Conflict("Недопустимый переход статуса заказа.");
        }

        var success = await _service.ChangeStatus(id, request.Status);

        if (!success)
            return Conflict("Не удалось изменить статус заказа.");

        order = await _service.GetById(id);

        return Ok(ToResponse(order!));
    }

    private static PrintOrderResponse ToResponse(PrintOrder order)
    {
        return new PrintOrderResponse
        {
            Id = order.Id,
            Number = order.Number,
            Title = order.Title,
            Description = order.Description,
            Status = order.Status,
            ProductTypeId = order.ProductTypeId,
            CreatedByUserId = order.CreatedByUserId,
            AssigneeUserId = order.AssigneeUserId
        };
    }
}
