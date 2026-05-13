using RevanApiTask.DTOs;

namespace RevanApiTask.Services;

public interface IItemService
{
    Task<List<ItemGetDto>> GetAllAsync();

    Task<ItemGetDto?> GetByIdAsync(int id);

    Task CreateAsync(ItemCreateDto dto);

    Task UpdateAsync(int id, ItemUpdateDto dto);

    Task DeleteAsync(int id);
}