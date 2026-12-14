using Microsoft.EntityFrameworkCore;
using TowerFlow.API.Data;
using TowerFlow.API.Models;

namespace TowerFlow.API.Repositories;

public class CondominioRepository : ICondominioRepository
{
    private readonly TowerFlowDbContext _context;

    public CondominioRepository(TowerFlowDbContext context) => _context = context;

    public async Task<IEnumerable<Condominio>> GetAllAsync() =>
        await _context.Condominios.AsNoTracking().ToListAsync();

    public async Task<Condominio?> GetByIdAsync(int id) =>
        await _context.Condominios.FindAsync(id);

    public async Task<Condominio> AddAsync(Condominio condominio)
    {
        _context.Condominios.Add(condominio);
        await _context.SaveChangesAsync();
        return condominio;
    }

    public async Task<Condominio> UpdateAsync(Condominio condominio)
    {
        _context.Condominios.Update(condominio);
        await _context.SaveChangesAsync();
        return condominio;
    }

    public async Task DeleteAsync(Condominio condominio)
    {
        _context.Condominios.Remove(condominio);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsCnpjAsync(string cnpj, int? excludeId = null)
    {
        var query = _context.Condominios.Where(c => c.Cnpj == cnpj);
        if (excludeId.HasValue)
            query = query.Where(c => c.IdCondominio != excludeId.Value);
        return await query.AnyAsync();
    }
}