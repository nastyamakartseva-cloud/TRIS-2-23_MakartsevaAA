using backend.Models;

namespace backend.Services;

public interface IPrintOrderService
{
    List<PrintOrder> GetAll();

    PrintOrder? GetById(int id);

    PrintOrder Create(string title, int productTypeId, string description);

    bool Assign(int id, int assigneeUserId);

    bool ChangeStatus(int id, string status);
}