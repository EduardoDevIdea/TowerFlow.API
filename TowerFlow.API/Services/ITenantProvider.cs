namespace TowerFlow.API.Services;

public interface ITenantProvider
{
    int? CurrentCondominioId { get; }
}