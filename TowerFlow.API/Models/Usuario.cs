namespace TowerFlow.API.Models;

public class Usuario
{
    public int IdUsuario { get; set; }
    public int? IdCondominio { get; set; } // null apenas para suporte
    public string Nome { get; set; } = string.Empty;
    public string Sobrenome { get; set; } = string.Empty;
    public string CpfCnpj { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public bool Ativo { get; set; } = true;
    public string Papel { get; set; } = string.Empty; // suporte, administrador, portaria

    public Condominio? Condominio { get; set; }
}