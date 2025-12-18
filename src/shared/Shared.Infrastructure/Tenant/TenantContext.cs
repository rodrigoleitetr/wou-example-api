namespace Shared.Infrastructure.Tenant;

/// <summary>
/// Contexto do tenant atual na requisição HTTP
/// </summary>
public class TenantContext
{
    public Guid? TenantId { get; set; }
    public string? TenantName { get; set; }
    public bool IsResolved => TenantId.HasValue;
}

