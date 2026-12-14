using System.ComponentModel.DataAnnotations;

namespace TowerFlow.API.DTOs;

public class CreateCondominioDto
    {
        [Required, MaxLength(200)]
        public string Nome { get; set; } = string.Empty;

        [Required, MaxLength(18)]
        public string Cnpj { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string TelefoneAdm { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? TelefonePortaria { get; set; }

        [Required, MaxLength(10)]
        public string Cep { get; set; } = string.Empty;

        [Required, MaxLength(300)]
        public string Logradouro { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Numero { get; set; }

        [MaxLength(100)]
        public string? Complemento { get; set; }

        [Required, MaxLength(100)]
        public string Bairro { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Cidade { get; set; } = string.Empty;

        [Required, MaxLength(2)]
        public string Estado { get; set; } = string.Empty;
    }
