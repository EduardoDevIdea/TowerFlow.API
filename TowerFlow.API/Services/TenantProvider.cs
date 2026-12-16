using System.Security.Claims;

namespace TowerFlow.API.Services;

public class TenantProvider : ITenantProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public TenantProvider(IHttpContextAccessor httpContextAccessor) =>
        _httpContextAccessor = httpContextAccessor;

    public int? CurrentCondominioId
    {
        get
        {
            var claim = _httpContextAccessor.HttpContext?.User
                .FindFirst("id_condominio")?.Value;
            return int.TryParse(claim, out var id) ? id : null;
        }
    }
}