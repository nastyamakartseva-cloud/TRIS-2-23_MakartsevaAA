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

    // Получение списка заказов
    [HttpGet]
    public ActionResult<List<PrintOrderResponse>> GetAll()
    {
        var orders = _service.GetAll();
        return Ok(orders.Select(ToResponse).ToList());
    }

    // Получение одного заказа
    [HttpGet("{id}")]
    public ActionResult<PrintOrderResponse> GetById(int id)
    {
        var order = _service.GetById(id);

        if (order == null)
            return NotFound();

        return Ok(ToResponse(order));
    }

    // Создание заказа
    [HttpPost]
    public ActionResult<PrintOrderResponse> Create(
        CreatePrintOrderRequest request)
    {
        try
        {
            var order = _service.Create(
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

    // Назначение исполнителя
    [HttpPatch("{id}/assignee")]
    public ActionResult<PrintOrderResponse> Assign(
        int id,
        AssignPrintOrderRequest request)
    {
        var order = _service.GetById(id);

        if (order == null)
            return NotFound();

        _service.Assign(id, request.AssigneeUserId);

        return Ok(ToResponse(order));
    }

    // Изменение статуса
    [HttpPatch("{id}/status")]
    public ActionResult<PrintOrderResponse> ChangeStatus(
        int id,
        ChangePrintOrderStatusRequest request)
    {
        var order = _service.GetById(id);

        if (order == null)
            return NotFound();

        var allowedStatuses = new[]
        {
            "New",
            "InProgress",
            "Closed",
            "Cancelled"
        };

        if (!allowedStatuses.Contains(request.Status))
            return BadRequest("Неизвестный статус заказа.");

        if (request.Status == "InProgress" &&
            order.AssigneeUserId == null)
        {
            return Conflict("Нельзя начать работу без назначенного исполнителя.");
        }

        _service.ChangeStatus(id, request.Status);

        return Ok(ToResponse(order));
    }

    // Преобразование модели в DTO ответа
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