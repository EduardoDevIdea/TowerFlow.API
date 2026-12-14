using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TowerFlow.API.DTOs;
using TowerFlow.API.Services;

namespace TowerFlow.API.Controllers;

[ApiController]
[Route("api/condominios")]
[Authorize(Roles = "suporte")]
public class CondominiosController : ControllerBase
{
    private readonly ICondominioService _service;

    public CondominiosController(ICondominioService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CondominioDto>>> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CondominioDto>> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<CondominioDto>> Create([FromBody] CreateCondominioDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.IdCondominio }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CondominioDto>> Update(int id, [FromBody] UpdateCondominioDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);
        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}