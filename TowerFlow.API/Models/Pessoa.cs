namespace TowerFlow.API.Models;

public class Pessoa
{
    public int IdPessoa { get; set; }
    public int IdCondominio { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Sobrenome { get; set; } = string.Empty;
    public string CpfCnpj { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public bool Morador { get; set; }
    public bool Sindico { get; set; }
    public bool Proprietario { get; set; }

    public Condominio? Condominio { get; set; }
}