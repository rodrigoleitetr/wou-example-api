using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Infrastructure.Tenant;

namespace Shared.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Registrar serviços de Tenant (infraestrutura core compartilhada)
        services.AddScoped<ITenantContextAccessor, TenantContextAccessor>();
        services.AddScoped<IDbContextProvider, DbContextProvider>();
        services.AddScoped<ISecretProvider, SecretProvider>();
        
        // NOTA: ITenantStore deve ser registrado pelo módulo Tenants
        // services.AddScoped<ITenantStore, TenantStore>();

        // TODO: Registrar serviços de infraestrutura
        // - Banco de Dados (DbContext) - usar IDbContextProvider para obter connection string
        // - Cache (Redis/AWS)
        // - Filas
        // - Telemetria/Logs
        // - Gerenciamento de Erros

        return services;
    }
}

