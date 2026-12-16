using TowerFlow.API.DTOs;
using TowerFlow.API.Exceptions;
using TowerFlow.API.Models;
using TowerFlow.API.Repositories;

namespace TowerFlow.API.Services;

public class PessoaService : IPessoaService
{
    private readonly IPessoaRepository _repository;
    private readonly ITenantProvider _tenantProvider;

    public PessoaService(IPessoaRepository repository, ITenantProvider tenantProvider)
    {
        _repository = repository;
        _tenantProvider = tenantProvider;
    }

    public async Task<IEnumerable<PessoaDto>> GetAllAsync()
    {
        var pessoas = await _repository.GetAllAsync();
        return pessoas.Select(ToDto);
    }

    public async Task<PessoaDto> GetByIdAsync(int id)
    {
        var pessoa = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Pessoa com id {id} não encontrada.");
        return ToDto(pessoa);
    }

    public async Task<PessoaDto> CreateAsync(CreatePessoaDto dto)
    {
        ValidarTiposPessoa(dto.Morador, dto.Sindico, dto.Proprietario);

        var idCondominio = _tenantProvider.CurrentCondominioId
            ?? throw new BusinessRuleException("Usuário não está vinculado a um condomínio.");

        if (await _repository.ExistsCpfCnpjAsync(dto.CpfCnpj, idCondominio))
            throw new InvalidOperationException($"Já existe uma pessoa com o CPF/CNPJ {dto.CpfCnpj} neste condomínio.");

        if (!string.IsNullOrWhiteSpace(dto.Email) &&
            await _repository.ExistsEmailAsync(dto.Email, idCondominio))
            throw new InvalidOperationException($"Já existe uma pessoa com o email {dto.Email} neste condomínio.");

        var pessoa = new Pessoa
        {
            IdCondominio = idCondominio,
            Nome = dto.Nome,
            Sobrenome = dto.Sobrenome,
            CpfCnpj = dto.CpfCnpj,
            Telefone = dto.Telefone,
            Email = dto.Email,
            Morador = dto.Morador,
            Sindico = dto.Sindico,
            Proprietario = dto.Proprietario
        };

        var created = await _repository.AddAsync(pessoa);
        return ToDto(created);
    }

    public async Task<PessoaDto> UpdateAsync(int id, UpdatePessoaDto dto)
    {
        var pessoa = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Pessoa com id {id} não encontrada.");

        ValidarTiposPessoa(dto.Morador, dto.Sindico, dto.Proprietario);

        if (await _repository.ExistsCpfCnpjAsync(dto.CpfCnpj, pessoa.IdCondominio, id))
            throw new InvalidOperationException($"Já existe outra pessoa com o CPF/CNPJ {dto.CpfCnpj} neste condomínio.");

        if (!string.IsNullOrWhiteSpace(dto.Email) &&
            await _repository.ExistsEmailAsync(dto.Email, pessoa.IdCondominio, id))
            throw new InvalidOperationException($"Já existe outra pessoa com o email {dto.Email} neste condomínio.");

        pessoa.Nome = dto.Nome;
        pessoa.Sobrenome = dto.Sobrenome;
        pessoa.CpfCnpj = dto.CpfCnpj;
        pessoa.Telefone = dto.Telefone;
        pessoa.Email = dto.Email;
        pessoa.Morador = dto.Morador;
        pessoa.Sindico = dto.Sindico;
        pessoa.Proprietario = dto.Proprietario;

        var updated = await _repository.UpdateAsync(pessoa);
        return ToDto(updated);
    }

    public async Task DeleteAsync(int id)
    {
        var pessoa = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Pessoa com id {id} não encontrada.");

        // Verificação de integridade: pessoa que é síndico responsável por torre ou proprietária de unidade
        // não pode ser excluída (será implementado quando Torre e Unidade existirem)
        await _repository.DeleteAsync(pessoa);
    }

    private static void ValidarTiposPessoa(bool morador, bool sindico, bool proprietario)
    {
        if (!morador && !sindico && !proprietario)
            throw new BusinessRuleException("A pessoa deve ser ao menos morador, síndico ou proprietário.");
    }

    private static PessoaDto ToDto(Pessoa p) => new()
    {
        IdPessoa = p.IdPessoa,
        IdCondominio = p.IdCondominio,
        Nome = p.Nome,
        Sobrenome = p.Sobrenome,
        CpfCnpj = p.CpfCnpj,
        Telefone = p.Telefone,
        Email = p.Email,
        Morador = p.Morador,
        Sindico = p.Sindico,
        Proprietario = p.Proprietario
    };
}