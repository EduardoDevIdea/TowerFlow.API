using Microsoft.EntityFrameworkCore;
using TowerFlow.API.Data;
using TowerFlow.API.Models;

namespace TowerFlow.API.Repositories;

public class PessoaRepository : IPessoaRepository
{
    private readonly TowerFlowDbContext _context;

    public PessoaRepository(TowerFlowDbContext context) => _context = context;

    public async Task<IEnumerable<Pessoa>> GetAllAsync() =>
        await _context.Pessoas.AsNoTracking().ToListAsync();


    public async Task<Pessoa?> GetByIdAsync(int id) =>
        await _context.Pessoas.FirstOrDefaultAsync(p => p.IdPessoa == id);
    // Foi usado FirstOrDefaultAsync ao invés de FindAsync, porque FirstOrDefaultAsync aplica filtro global e o FindAsync não aplica. Existe um filtro global em Pessoa no Data towerFlowDbContext, necessário para filtrar apenas pessoas com o IdCondominio correspondente.

    public async Task<Pessoa> AddAsync(Pessoa pessoa)
    {
        _context.Pessoas.Add(pessoa);
        await _context.SaveChangesAsync();
        return pessoa;
    }

    public async Task<Pessoa> UpdateAsync(Pessoa pessoa)
    {
        _context.Pessoas.Update(pessoa);
        await _context.SaveChangesAsync();
        return pessoa;
    }

    public async Task DeleteAsync(Pessoa pessoa)
    {
        _context.Pessoas.Remove(pessoa);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsCpfCnpjAsync(string cpfCnpj, int idCondominio, int? excludeId = null)
    {
        var query = _context.Pessoas
            .Where(p => p.CpfCnpj == cpfCnpj && p.IdCondominio == idCondominio);
        if (excludeId.HasValue)
            query = query.Where(p => p.IdPessoa != excludeId.Value);
        return await query.AnyAsync();
    }

    public async Task<bool> ExistsEmailAsync(string email, int idCondominio, int? excludeId = null)
    {
        var query = _context.Pessoas
            .Where(p => p.Email == email && p.IdCondominio == idCondominio);
        if (excludeId.HasValue)
            query = query.Where(p => p.IdPessoa != excludeId.Value);
        return await query.AnyAsync();
    }
}