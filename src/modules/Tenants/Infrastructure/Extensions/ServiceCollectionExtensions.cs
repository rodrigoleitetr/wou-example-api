using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Infrastructure.Tenant;
using Tenants.Infrastructure.Repositories;

namespace Tenants.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddTenantServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Registrar repositório de Tenant (usa banco master compartilhado)
        services.AddScoped<ITenantRepository, TenantRepository>();
        
        // Registrar TenantStore (implementa ITenantStore do Shared.Infrastructure)
        services.AddScoped<ITenantStore, TenantStore>();

        return services;
    }
}

