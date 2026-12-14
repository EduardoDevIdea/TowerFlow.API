using Microsoft.EntityFrameworkCore;
using TowerFlow.API.Data;
using TowerFlow.API.Models;

namespace TowerFlow.API.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly TowerFlowDbContext _context;

    public UsuarioRepository(TowerFlowDbContext context) => _context = context;

    public async Task<IEnumerable<Usuario>> GetAllAsync() =>
        await _context.Usuarios.AsNoTracking().ToListAsync();

    public async Task<Usuario?> GetByIdAsync(int id) =>
        await _context.Usuarios.FindAsync(id);

    public async Task<Usuario> AddAsync(Usuario usuario)
    {
        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();
        return usuario;
    }

    public async Task<Usuario> UpdateAsync(Usuario usuario)
    {
        _context.Usuarios.Update(usuario);
        await _context.SaveChangesAsync();
        return usuario;
    }

    public async Task DeleteAsync(Usuario usuario)
    {
        _context.Usuarios.Remove(usuario);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsEmailAsync(string email, int? excludeId = null)
    {
        var query = _context.Usuarios.Where(u => u.Email == email);
        if (excludeId.HasValue)
            query = query.Where(u => u.IdUsuario != excludeId.Value);
        return await query.AnyAsync();
    }

    public async Task<bool> ExistsCpfCnpjAsync(string cpfCnpj, int? excludeId = null)
    {
        var query = _context.Usuarios.Where(u => u.CpfCnpj == cpfCnpj);
        if (excludeId.HasValue)
            query = query.Where(u => u.IdUsuario != excludeId.Value);
        return await query.AnyAsync();
    }

    public async Task<bool> ExistsByCondominioAsync(int idCondominio) =>
        await _context.Usuarios.AnyAsync(u => u.IdCondominio == idCondominio);

    public async Task<bool> ExistsByCondominioAndPapelAsync(int idCondominio, string papel) =>
        await _context.Usuarios.AnyAsync(u => u.IdCondominio == idCondominio && u.Papel == papel);
}