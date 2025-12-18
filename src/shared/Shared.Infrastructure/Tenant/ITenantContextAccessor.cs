namespace Shared.Infrastructure.Tenant;

/// <summary>
/// Acessor para obter o contexto do tenant atual
/// </summary>
public interface ITenantContextAccessor
{
    TenantContext GetTenantContext();
    void SetTenantContext(TenantContext context);
}

