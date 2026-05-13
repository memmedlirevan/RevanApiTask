using RevanApiTask.Entities;

namespace RevanApiTask.Repositories;

public interface IItemRepository
{
    Task<List<Item>> GetAllAsync();

    Task<Item?> GetByIdAsync(int id);

    Task AddAsync(Item item);

    Task UpdateAsync(Item item);

    Task DeleteAsync(Item item);
}
