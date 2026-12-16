using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TowerFlow.API.DTOs;
using TowerFlow.API.Services;

namespace TowerFlow.API.Controllers;

[ApiController]
[Route("api/pessoas")]
[Authorize(Roles = "administrador,portaria")]
public class PessoasController : ControllerBase
{
    private readonly IPessoaService _service;

    public PessoasController(IPessoaService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PessoaDto>>> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PessoaDto>> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<PessoaDto>> Create([FromBody] CreatePessoaDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.IdPessoa }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<PessoaDto>> Update(int id, [FromBody] UpdatePessoaDto dto)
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