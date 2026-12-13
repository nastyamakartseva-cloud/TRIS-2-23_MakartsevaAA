using backend.Dtos;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/print-orders")]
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

    [HttpGet]
    public async Task<ActionResult<List<PrintOrderResponse>>> GetAll()
    {
        var orders = await _service.GetAll();
        return Ok(orders.Select(ToResponse).ToList());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PrintOrderResponse>> GetById(int id)
    {
        var order = await _service.GetById(id);

        if (order == null)
            return NotFound();

        return Ok(ToResponse(order));
    }

    [HttpPost]
    public async Task<ActionResult<PrintOrderResponse>> Create(
        CreatePrintOrderRequest request)
    {
        try
        {
            var order = await _service.Create(
                request.Title,
                request.ProductTypeId,
                request.Description);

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
    public async Task<ActionResult<PrintOrderResponse>> Assign(
        int id,
        AssignPrintOrderRequest request)
    {
        var success = await _service.Assign(id, request.AssigneeUserId);

        if (!success)
            return NotFound();

        var order = await _service.GetById(id);

        return Ok(ToResponse(order!));
    }

    [HttpPatch("{id}/status")]
    public async Task<ActionResult<PrintOrderResponse>> ChangeStatus(
        int id,
        ChangePrintOrderStatusRequest request)
    {
        var order = await _service.GetById(id);

        if (order == null)
            return NotFound();

        var allowedStatuses = new[]
        {
            "New", "InProgress", "Closed", "Cancelled"
        };

        if (!allowedStatuses.Contains(request.Status))
            return BadRequest("Неизвестный статус заказа.");

        if (request.Status == "InProgress" &&
            order.AssigneeUserId == null)
        {
            return Conflict(
                "Нельзя начать работу без назначенного исполнителя.");
        }

        await _service.ChangeStatus(id, request.Status);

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
