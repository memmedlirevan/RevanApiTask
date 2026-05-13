using Microsoft.AspNetCore.Mvc;
using RevanApiTask.DTOs;
using RevanApiTask.Services;

namespace RevanApiTask.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemsController : ControllerBase
{
    private readonly IItemService _service;

    public ItemsController(IItemService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(ItemCreateDto dto)
    {
        await _service.CreateAsync(dto);
        return Ok("Item created");
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, ItemUpdateDto dto)
    {
        await _service.UpdateAsync(id, dto);
        return Ok("Item updated");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return Ok("Item deleted");
    }
}
