
using backend.Models;

namespace backend.Services;

public interface IPrintOrderService
{
    Task<List<PrintOrder>> GetAll();
    Task<PrintOrder?> GetById(int id);
    Task<PrintOrder> Create(string title, int productTypeId, string description);
    Task<bool> Assign(int id, int assigneeUserId);
    Task<bool> ChangeStatus(int id, string status);
}
