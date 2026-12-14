using TowerFlow.API.DTOs;
using TowerFlow.API.Exceptions;
using TowerFlow.API.Models;
using TowerFlow.API.Repositories;

namespace TowerFlow.API.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepository _repository;
    private readonly ICondominioRepository _condominioRepository;

    public UsuarioService(IUsuarioRepository repository, ICondominioRepository condominioRepository)
    {
        _repository = repository;
        _condominioRepository = condominioRepository;
    }

    private static readonly string[] PapeisValidos = { "suporte", "administrador", "portaria" };

    public async Task<IEnumerable<UsuarioDto>> GetAllAsync()
    {
        var usuarios = await _repository.GetAllAsync();
        return usuarios.Select(ToDto);
    }

    public async Task<UsuarioDto> GetByIdAsync(int id)
    {
        var usuario = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Usuário com id {id} não encontrado.");
        return ToDto(usuario);
    }

    public async Task<UsuarioDto> CreateAsync(CreateUsuarioDto dto)
    {
        ValidarPapel(dto.Papel);
        await ValidarVinculoCondominioAsync(dto.Papel, dto.IdCondominio);

        if (await _repository.ExistsEmailAsync(dto.Email))
            throw new InvalidOperationException($"Já existe um usuário com o email {dto.Email}.");

        if (await _repository.ExistsCpfCnpjAsync(dto.CpfCnpj))
            throw new InvalidOperationException($"Já existe um usuário com o CPF/CNPJ {dto.CpfCnpj}.");

        var usuario = new Usuario
        {
            IdCondominio = dto.IdCondominio,
            Nome = dto.Nome,
            Sobrenome = dto.Sobrenome,
            CpfCnpj = dto.CpfCnpj,
            Email = dto.Email,
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(dto.Senha),
            Ativo = true,
            Papel = dto.Papel
        };

        var created = await _repository.AddAsync(usuario);
        return ToDto(created);
    }

    public async Task<UsuarioDto> UpdateAsync(int id, UpdateUsuarioDto dto)
    {
        var usuario = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Usuário com id {id} não encontrado.");

        ValidarPapel(dto.Papel);
        await ValidarVinculoCondominioAsync(dto.Papel, dto.IdCondominio);

        if (await _repository.ExistsEmailAsync(dto.Email, id))
            throw new InvalidOperationException($"Já existe outro usuário com o email {dto.Email}.");

        if (await _repository.ExistsCpfCnpjAsync(dto.CpfCnpj, id))
            throw new InvalidOperationException($"Já existe outro usuário com o CPF/CNPJ {dto.CpfCnpj}.");

        usuario.IdCondominio = dto.IdCondominio;
        usuario.Nome = dto.Nome;
        usuario.Sobrenome = dto.Sobrenome;
        usuario.CpfCnpj = dto.CpfCnpj;
        usuario.Email = dto.Email;
        usuario.Papel = dto.Papel;
        usuario.Ativo = dto.Ativo;

        if (!string.IsNullOrWhiteSpace(dto.Senha))
            usuario.SenhaHash = BCrypt.Net.BCrypt.HashPassword(dto.Senha);

        var updated = await _repository.UpdateAsync(usuario);
        return ToDto(updated);
    }

    public async Task DeleteAsync(int id)
    {
        var usuario = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Usuário com id {id} não encontrado.");

        if (usuario.Papel == "suporte")
            throw new BusinessRuleException("Usuários do tipo suporte não podem ser excluídos.");

        await _repository.DeleteAsync(usuario);
    }

    private static void ValidarPapel(string papel)
    {
        if (!PapeisValidos.Contains(papel.ToLower()))
            throw new BusinessRuleException(
                $"Papel inválido. Valores aceitos: {string.Join(", ", PapeisValidos)}.");
    }

    private async Task ValidarVinculoCondominioAsync(string papel, int? idCondominio)
    {
        if (papel.ToLower() == "suporte")
        {
            if (idCondominio.HasValue)
                throw new BusinessRuleException("Usuário suporte não deve ser vinculado a um condomínio.");
            return;
        }

        // administrador e portaria exigem condomínio
        if (!idCondominio.HasValue)
            throw new BusinessRuleException($"Usuário do tipo {papel} deve ser vinculado a um condomínio.");

        var condominio = await _condominioRepository.GetByIdAsync(idCondominio.Value);
        if (condominio == null)
            throw new KeyNotFoundException($"Condomínio com id {idCondominio} não encontrado.");
    }

    private static UsuarioDto ToDto(Usuario u) => new()
    {
        IdUsuario = u.IdUsuario,
        IdCondominio = u.IdCondominio,
        Nome = u.Nome,
        Sobrenome = u.Sobrenome,
        CpfCnpj = u.CpfCnpj,
        Email = u.Email,
        Ativo = u.Ativo,
        Papel = u.Papel
    };
}