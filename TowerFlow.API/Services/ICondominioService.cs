using TowerFlow.API.DTOs;

namespace TowerFlow.API.Services;

public interface ICondominioService
{
    Task<IEnumerable<CondominioDto>> GetAllAsync();
    Task<CondominioDto> GetByIdAsync(int id);
    Task<CondominioDto> CreateAsync(CreateCondominioDto dto);
    Task<CondominioDto> UpdateAsync(int id, UpdateCondominioDto dto);
    Task DeleteAsync(int id);
}