using RevanApiTask.DTOs;

namespace RevanApiTask.Services;

public interface IOrderService
{
    Task<List<OrderGetDto>> GetAllAsync();

    Task<OrderGetDto?> GetByIdAsync(int id);

    Task CreateAsync(OrderCreateDto dto);

    Task DeleteAsync(int id);
}