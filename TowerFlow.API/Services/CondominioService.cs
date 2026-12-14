using TowerFlow.API.DTOs;
using TowerFlow.API.Models;
using TowerFlow.API.Repositories;

namespace TowerFlow.API.Services;

public class CondominioService : ICondominioService
{
    private readonly ICondominioRepository _repository;

    public CondominioService(ICondominioRepository repository) => _repository = repository;

    public async Task<IEnumerable<CondominioDto>> GetAllAsync()
    {
        var condominios = await _repository.GetAllAsync();
        return condominios.Select(ToDto);
    }

    public async Task<CondominioDto> GetByIdAsync(int id)
    {
        var condominio = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Condomínio com id {id} não encontrado.");
        return ToDto(condominio);
    }

    public async Task<CondominioDto> CreateAsync(CreateCondominioDto dto)
    {
        if (await _repository.ExistsCnpjAsync(dto.Cnpj))
            throw new InvalidOperationException($"Já existe um condomínio com o CNPJ {dto.Cnpj}.");

        var condominio = new Condominio
        {
            Nome = dto.Nome,
            Cnpj = dto.Cnpj,
            TelefoneAdm = dto.TelefoneAdm,
            TelefonePortaria = dto.TelefonePortaria,
            Ativo = true,
            Cep = dto.Cep,
            Logradouro = dto.Logradouro,
            Numero = dto.Numero,
            Complemento = dto.Complemento,
            Bairro = dto.Bairro,
            Cidade = dto.Cidade,
            Estado = dto.Estado,
            DataHoraCadastro = DateTime.Now
        };

        var created = await _repository.AddAsync(condominio);
        return ToDto(created);
    }

    public async Task<CondominioDto> UpdateAsync(int id, UpdateCondominioDto dto)
    {
        var condominio = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Condomínio com id {id} não encontrado.");

        if (await _repository.ExistsCnpjAsync(dto.Cnpj, id))
            throw new InvalidOperationException($"Já existe outro condomínio com o CNPJ {dto.Cnpj}.");

        condominio.Nome = dto.Nome;
        condominio.Cnpj = dto.Cnpj;
        condominio.TelefoneAdm = dto.TelefoneAdm;
        condominio.TelefonePortaria = dto.TelefonePortaria;
        condominio.Ativo = dto.Ativo;
        condominio.Cep = dto.Cep;
        condominio.Logradouro = dto.Logradouro;
        condominio.Numero = dto.Numero;
        condominio.Complemento = dto.Complemento;
        condominio.Bairro = dto.Bairro;
        condominio.Cidade = dto.Cidade;
        condominio.Estado = dto.Estado;

        var updated = await _repository.UpdateAsync(condominio);
        return ToDto(updated);
    }

    public async Task DeleteAsync(int id)
    {
        var condominio = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Condomínio com id {id} não encontrado.");

        // Verificação de integridade: condomínio com usuários vinculados não pode ser excluído
        // (implementaremos quando UsuarioRepository existir; por ora, confiamos na FK Restrict do MySQL)
        await _repository.DeleteAsync(condominio);
    }

    private static CondominioDto ToDto(Condominio c) => new()
    {
        IdCondominio = c.IdCondominio,
        Nome = c.Nome,
        Cnpj = c.Cnpj,
        TelefoneAdm = c.TelefoneAdm,
        TelefonePortaria = c.TelefonePortaria,
        Ativo = c.Ativo,
        Cep = c.Cep,
        Logradouro = c.Logradouro,
        Numero = c.Numero,
        Complemento = c.Complemento,
        Bairro = c.Bairro,
        Cidade = c.Cidade,
        Estado = c.Estado,
        DataHoraCadastro = c.DataHoraCadastro
    };
}