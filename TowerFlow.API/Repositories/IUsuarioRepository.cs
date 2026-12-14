using TowerFlow.API.Models;

namespace TowerFlow.API.Repositories;

public interface IUsuarioRepository
{
    Task<IEnumerable<Usuario>> GetAllAsync();
    Task<Usuario?> GetByIdAsync(int id);
    Task<Usuario> AddAsync(Usuario usuario);
    Task<Usuario> UpdateAsync(Usuario usuario);
    Task DeleteAsync(Usuario usuario);
    Task<bool> ExistsEmailAsync(string email, int? excludeId = null);
    Task<bool> ExistsCpfCnpjAsync(string cpfCnpj, int? excludeId = null);
    Task<bool> ExistsByCondominioAsync(int idCondominio);
    Task<bool> ExistsByCondominioAndPapelAsync(int idCondominio, string papel);
}