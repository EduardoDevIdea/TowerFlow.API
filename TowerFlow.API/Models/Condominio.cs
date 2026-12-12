namespace TowerFlow.API.Models;

public class Condominio
{
    public int IdCondominio { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cnpj { get; set; } = string.Empty;
    public string TelefoneAdm { get; set; } = string.Empty;
    public string? TelefonePortaria { get; set; }
    public bool Ativo { get; set; } = true;
    public string Cep { get; set; } = string.Empty;
    public string Logradouro { get; set; } = string.Empty;
    public string? Numero { get; set; }
    public string? Complemento { get; set; }
    public string Bairro { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public DateTime DataHoraCadastro { get; set; } = DateTime.Now;
    public string? Assinatura { get; set; }
    public DateTime? DataAssinatura { get; set; }
    public DateTime? DataVencimentoAssinatura { get; set; }
}