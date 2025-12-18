using Microsoft.Extensions.Configuration;
using Shared.Infrastructure.Tenant;

namespace Shared.Infrastructure.Tenant;

/// <summary>
/// Provider que retorna a instância do DbContext baseada no tenant atual
/// </summary>
public interface IDbContextProvider
{
    /// <summary>
    /// Obtém a connection string do tenant atual
    /// </summary>
    Task<string> GetConnectionStringAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtém as informações do tenant atual
    /// </summary>
    Task<TenantInfo?> GetCurrentTenantAsync(CancellationToken cancellationToken = default);
}

public class DbContextProvider : IDbContextProvider
{
    private readonly ITenantContextAccessor _tenantContextAccessor;
    private readonly ITenantStore _tenantStore;
    private readonly IConfiguration _configuration;
    private readonly ISecretProvider _secretProvider;

    public DbContextProvider(
        ITenantContextAccessor tenantContextAccessor,
        ITenantStore tenantStore,
        IConfiguration configuration,
        ISecretProvider secretProvider)
    {
        _tenantContextAccessor = tenantContextAccessor;
        _tenantStore = tenantStore;
        _configuration = configuration;
        _secretProvider = secretProvider;
    }

    public async Task<string> GetConnectionStringAsync(CancellationToken cancellationToken = default)
    {
        var tenant = await GetCurrentTenantAsync(cancellationToken);
        
        if (tenant == null)
        {
            throw new InvalidOperationException("Tenant não foi resolvido. Certifique-se de que o middleware de tenant está configurado.");
        }

        // Buscar credenciais do secret provider (AWS Secrets Manager, Azure Key Vault, etc.)
        var credentials = await _secretProvider.GetSecretAsync(tenant.SecretName, cancellationToken);
        
        // Construir connection string
        // Exemplo: "Server={DbHost},{DbPort};Database={DbName};User Id={User};Password={Password};..."
        var connectionString = BuildConnectionString(tenant, credentials);
        
        return connectionString;
    }

    public async Task<TenantInfo?> GetCurrentTenantAsync(CancellationToken cancellationToken = default)
    {
        var context = _tenantContextAccessor.GetTenantContext();
        
        if (!context.IsResolved || !context.TenantId.HasValue)
        {
            return null;
        }

        return await _tenantStore.GetTenantByIdAsync(context.TenantId.Value, cancellationToken);
    }

    private string BuildConnectionString(TenantInfo tenant, Dictionary<string, string> credentials)
    {
        // TODO: Implementar construção da connection string baseada no provider de banco
        // Exemplo para SQL Server:
        // return $"Server={tenant.DbHost},{tenant.DbPort};Database={tenant.DbName};User Id={credentials["username"]};Password={credentials["password"]};TrustServerCertificate=True;";
        
        // Exemplo para PostgreSQL:
        // return $"Host={tenant.DbHost};Port={tenant.DbPort};Database={tenant.DbName};Username={credentials["username"]};Password={credentials["password"]};";
        
        throw new NotImplementedException("Implementar BuildConnectionString baseado no provider de banco de dados escolhido");
    }
}
