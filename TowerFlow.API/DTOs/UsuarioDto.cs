namespace TowerFlow.API.DTOs;

public class UsuarioDto
{
    public int IdUsuario { get; set; }
    public int? IdCondominio { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Sobrenome { get; set; } = string.Empty;
    public string CpfCnpj { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool Ativo { get; set; }
    public string Papel { get; set; } = string.Empty;
}