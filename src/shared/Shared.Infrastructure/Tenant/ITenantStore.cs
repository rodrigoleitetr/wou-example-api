namespace Shared.Infrastructure.Tenant;

/// <summary>
/// Abstração para buscar informações de tenant
/// Implementado pelo módulo Tenants
/// </summary>
public interface ITenantStore
{
    Task<TenantInfo?> GetTenantByIdAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task<TenantInfo?> GetTenantByNameAsync(string name, CancellationToken cancellationToken = default);
}

/// <summary>
/// Informações do tenant necessárias para construir a connection string
/// </summary>
public class TenantInfo
{
    public Guid Id { get; set; }
    public string DbHost { get; set; } = string.Empty;
    public int DbPort { get; set; }
    public string DbName { get; set; } = string.Empty;
    public string SecretName { get; set; } = string.Empty;
}

