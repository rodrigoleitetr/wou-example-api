using Shared.Infrastructure.Tenant;
using Tenants.Domain.Entities;
using Tenants.Infrastructure.Repositories;

namespace Tenants.Infrastructure;

/// <summary>
/// Implementação do ITenantStore que adapta o ITenantRepository para a interface compartilhada
/// </summary>
public class TenantStore : ITenantStore
{
    private readonly ITenantRepository _tenantRepository;

    public TenantStore(ITenantRepository tenantRepository)
    {
        _tenantRepository = tenantRepository;
    }

    public async Task<TenantInfo?> GetTenantByIdAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        var tenant = await _tenantRepository.GetByIdAsync(tenantId, cancellationToken);
        return tenant != null ? MapToTenantInfo(tenant) : null;
    }

    public async Task<TenantInfo?> GetTenantByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var tenant = await _tenantRepository.GetByNameAsync(name, cancellationToken);
        return tenant != null ? MapToTenantInfo(tenant) : null;
    }

    private static TenantInfo MapToTenantInfo(Tenant tenant)
    {
        return new TenantInfo
        {
            Id = tenant.Id,
            DbHost = tenant.DbHost,
            DbPort = tenant.DbPort,
            DbName = tenant.DbName,
            SecretName = tenant.SecretName
        };
    }
}

