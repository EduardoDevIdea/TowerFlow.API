using System.ComponentModel.DataAnnotations;

namespace TowerFlow.API.DTOs;

public class UpdateCondominioDto : CreateCondominioDto
{
    public bool Ativo { get; set; }
}
