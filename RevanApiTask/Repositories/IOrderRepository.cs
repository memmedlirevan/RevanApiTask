using RevanApiTask.Entities;

namespace RevanApiTask.Repositories;

public interface IOrderRepository
{
    Task<List<Order>> GetAllAsync();

    Task<Order?> GetByIdAsync(int id);

    Task AddAsync(Order order);

    Task DeleteAsync(Order order);
}
