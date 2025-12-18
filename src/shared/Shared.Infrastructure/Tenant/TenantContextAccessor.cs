using System.Threading;

namespace Shared.Infrastructure.Tenant;

/// <summary>
/// Implementação do acessor de contexto do tenant usando AsyncLocal para thread-safety
/// </summary>
public class TenantContextAccessor : ITenantContextAccessor
{
    private static readonly AsyncLocal<TenantContext> _tenantContext = new();

    public TenantContext GetTenantContext()
    {
        return _tenantContext.Value ?? new TenantContext();
    }

    public void SetTenantContext(TenantContext context)
    {
        _tenantContext.Value = context;
    }
}

