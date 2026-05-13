using RevanApiTask.DTOs;
using RevanApiTask.Entities;
using RevanApiTask.Repositories;

namespace RevanApiTask.Services;

public class ItemService : IItemService
{
    private readonly IItemRepository _repository;

    public ItemService(IItemRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ItemGetDto>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();

        return items.Select(x => new ItemGetDto
        {
            Id = x.Id,
            Name = x.Name,
            Price = x.Price,
            StockCount = x.StockCount
        }).ToList();
    }

    public async Task<ItemGetDto?> GetByIdAsync(int id)
    {
        var item = await _repository.GetByIdAsync(id);

        if (item == null)
            return null;

        return new ItemGetDto
        {
            Id = item.Id,
            Name = item.Name,
            Price = item.Price,
            StockCount = item.StockCount
        };
    }

    public async Task CreateAsync(ItemCreateDto dto)
    {
        var item = new Item
        {
            Name = dto.Name,
            Price = dto.Price,
            StockCount = dto.StockCount
        };

        await _repository.AddAsync(item);
    }

    public async Task UpdateAsync(int id, ItemUpdateDto dto)
    {
        var item = await _repository.GetByIdAsync(id);

        if (item == null)
            return;

        item.Name = dto.Name;
        item.Price = dto.Price;
        item.StockCount = dto.StockCount;

        await _repository.UpdateAsync(item);
    }

    public async Task DeleteAsync(int id)
    {
        var item = await _repository.GetByIdAsync(id);

        if (item == null)
            return;

        await _repository.DeleteAsync(item);
    }
}