using System.ComponentModel.DataAnnotations;

namespace TowerFlow.API.DTOs;

public class UpdateUsuarioDto
{
    // SEM [Required] — a obrigatoriedade depende do papel e é validada no Service
    public int? IdCondominio { get; set; }

    [Required, MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Sobrenome { get; set; } = string.Empty;

    [Required, MaxLength(18)]
    public string CpfCnpj { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    public string? Senha { get; set; } // opcional no update

    [Required]
    public string Papel { get; set; } = string.Empty;

    [Required]
    public bool Ativo { get; set; }
}