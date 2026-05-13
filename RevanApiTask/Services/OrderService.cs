using RevanApiTask.DTOs;
using RevanApiTask.Entities;
using RevanApiTask.Repositories;

namespace RevanApiTask.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IItemRepository _itemRepository;

    public OrderService(
        IOrderRepository orderRepository,
        IItemRepository itemRepository)
    {
        _orderRepository = orderRepository;
        _itemRepository = itemRepository;
    }

    public async Task<List<OrderGetDto>> GetAllAsync()
    {
        var orders = await _orderRepository.GetAllAsync();

        return orders.Select(x => new OrderGetDto
        {
            Id = x.Id,
            ItemId = x.ItemId,
            ItemName = x.ItemName,
            Count = x.Count,
            TotalAmount = x.TotalAmount,
            CreatedDate = x.CreatedDate
        }).ToList();
    }

    public async Task<OrderGetDto?> GetByIdAsync(int id)
    {
        var order = await _orderRepository.GetByIdAsync(id);

        if (order == null)
            return null;

        return new OrderGetDto
        {
            Id = order.Id,
            ItemId = order.ItemId,
            ItemName = order.ItemName,
            Count = order.Count,
            TotalAmount = order.TotalAmount,
            CreatedDate = order.CreatedDate
        };
    }

    public async Task CreateAsync(OrderCreateDto dto)
    {
        var item = await _itemRepository.GetByIdAsync(dto.ItemId);

        if (item == null)
            return;

        var order = new Order
        {
            ItemId = item.Id,
            ItemName = item.Name,
            Count = dto.Count,
            TotalAmount = item.Price * dto.Count,
            CreatedDate = DateTime.Now
        };

        item.StockCount = item.StockCount - dto.Count;

        await _itemRepository.UpdateAsync(item);

        await _orderRepository.AddAsync(order);
    }

    public async Task DeleteAsync(int id)
    {
        var order = await _orderRepository.GetByIdAsync(id);

        if (order == null)
            return;

        await _orderRepository.DeleteAsync(order);
    }
}
