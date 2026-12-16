using TowerFlow.API.DTOs;

namespace TowerFlow.API.Services;

public interface IPessoaService
{
    Task<IEnumerable<PessoaDto>> GetAllAsync();
    Task<PessoaDto> GetByIdAsync(int id);
    Task<PessoaDto> CreateAsync(CreatePessoaDto dto);
    Task<PessoaDto> UpdateAsync(int id, UpdatePessoaDto dto);
    Task DeleteAsync(int id);
}