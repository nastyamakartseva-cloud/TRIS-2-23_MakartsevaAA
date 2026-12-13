using backend.Models;

namespace backend.Services;

public class PrintOrderService : IPrintOrderService
{
    private readonly List<PrintOrder> _orders = new();
    private int _nextId = 1;
    private int _nextNumber = 1001;

    // Получение всех заказов
    public List<PrintOrder> GetAll()
    {
        return _orders;
    }

    // Получение одного заказа
    public PrintOrder? GetById(int id)
    {
        return _orders.FirstOrDefault(x => x.Id == id);
    }

    // Создание заказа
    public PrintOrder Create(string title, int productTypeId, string description)
    {
        var order = new PrintOrder
        {
            Id = _nextId++,
            Number = _nextNumber++,
            Title = title,
            ProductTypeId = productTypeId,
            Description = description,
            Status = "New",
            CreatedByUserId = 1,
            AssigneeUserId = null
        };

        _orders.Add(order);

        return order;
    }

    // Назначение исполнителя
    public bool Assign(int id, int assigneeUserId)
    {
        var order = GetById(id);

        if (order == null)
            return false;

        order.AssigneeUserId = assigneeUserId;
        return true;
    }

    // Изменение статуса
    public bool ChangeStatus(int id, string status)
    {
        var order = GetById(id);

        if (order == null)
            return false;

        if (status == "InProgress" && order.AssigneeUserId == null)
            return false;

        order.Status = status;
        return true;
    }
}