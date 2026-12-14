namespace TowerFlow.API.DTOs;

public class CondominioDto
{
    public int IdCondominio { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cnpj { get; set; } = string.Empty;
    public string TelefoneAdm { get; set; } = string.Empty;
    public string? TelefonePortaria { get; set; }
    public bool Ativo { get; set; }
    public string Cep { get; set; } = string.Empty;
    public string Logradouro { get; set; } = string.Empty;
    public string? Numero { get; set; }
    public string? Complemento { get; set; }
    public string Bairro { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public DateTime DataHoraCadastro { get; set; }
}