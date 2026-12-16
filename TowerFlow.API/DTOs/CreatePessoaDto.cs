using System.ComponentModel.DataAnnotations;

namespace TowerFlow.API.DTOs;

public class CreatePessoaDto
{
    [Required, MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Sobrenome { get; set; } = string.Empty;

    [Required, MaxLength(18)]
    public string CpfCnpj { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Telefone { get; set; } = string.Empty;

    [EmailAddress, MaxLength(200)]
    public string? Email { get; set; }

    public bool Morador { get; set; }
    public bool Sindico { get; set; }
    public bool Proprietario { get; set; }
}