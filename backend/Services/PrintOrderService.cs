using backend.Data;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class PrintOrderService : IPrintOrderService
{
    private readonly AppDbContext _context;

    public PrintOrderService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<PrintOrder>> GetAll()
    {
        return await _context.PrintOrders
            .OrderBy(x => x.Number)
            .ToListAsync();
    }

    public async Task<PrintOrder?> GetById(int id)
    {
        return await _context.PrintOrders
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<PrintOrder> Create(
        string title,
        int productTypeId,
        string description,
        int createdByUserId)
    {
        var lastNumber = await _context.PrintOrders
            .MaxAsync(x => (int?)x.Number) ?? 1000;

        var order = new PrintOrder
        {
            Number = lastNumber + 1,
            Title = title,
            ProductTypeId = productTypeId,
            Description = description,
            Status = "New",
            CreatedAt = DateTime.SpecifyKind(
                DateTime.Now,
                DateTimeKind.Unspecified),
            CreatedByUserId = createdByUserId,
            AssigneeUserId = null
        };

        _context.PrintOrders.Add(order);
        await _context.SaveChangesAsync();

        return order;
    }

    public async Task<bool> Assign(int id, int assigneeUserId)
    {
        var order = await GetById(id);

        if (order == null)
            return false;

        var printer = await _context.Users
            .FirstOrDefaultAsync(x =>
                x.Id == assigneeUserId && x.Role == "Printer");

        if (printer == null)
            return false;

        order.AssigneeUserId = assigneeUserId;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ChangeStatus(int id, string status)
    {
        var order = await GetById(id);

        if (order == null)
            return false;

        if (status == "InProgress" &&
            order.AssigneeUserId == null)
            return false;

        order.Status = status;

        await _context.SaveChangesAsync();
        return true;
    }
}