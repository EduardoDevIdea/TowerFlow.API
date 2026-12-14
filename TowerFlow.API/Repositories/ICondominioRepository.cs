using TowerFlow.API.Models;

namespace TowerFlow.API.Repositories;

public interface ICondominioRepository
{
    Task<IEnumerable<Condominio>> GetAllAsync();
    Task<Condominio?> GetByIdAsync(int id);
    Task<Condominio> AddAsync(Condominio condominio);
    Task<Condominio> UpdateAsync(Condominio condominio);
    Task DeleteAsync(Condominio condominio);
    Task<bool> ExistsCnpjAsync(string cnpj, int? excludeId = null);
}