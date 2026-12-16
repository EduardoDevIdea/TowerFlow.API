using TowerFlow.API.Models;

namespace TowerFlow.API.Repositories;

public interface IPessoaRepository
{
    Task<IEnumerable<Pessoa>> GetAllAsync();
    Task<Pessoa?> GetByIdAsync(int id);
    Task<Pessoa> AddAsync(Pessoa pessoa);
    Task<Pessoa> UpdateAsync(Pessoa pessoa);
    Task DeleteAsync(Pessoa pessoa);
    Task<bool> ExistsCpfCnpjAsync(string cpfCnpj, int idCondominio, int? excludeId = null);
    Task<bool> ExistsEmailAsync(string email, int idCondominio, int? excludeId = null);
}