using System.ComponentModel.DataAnnotations;

namespace TowerFlow.API.DTOs;

public class CreateUsuarioDto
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

    [Required, MinLength(6), MaxLength(100)]
    public string Senha { get; set; } = string.Empty;

    [Required]
    public string Papel { get; set; } = string.Empty; // suporte, administrador, portaria
}