namespace Shared.Infrastructure.Tenant;

/// <summary>
/// Provider para buscar secrets (AWS Secrets Manager, Azure Key Vault, etc.)
/// </summary>
public interface ISecretProvider
{
    Task<Dictionary<string, string>> GetSecretAsync(string secretName, CancellationToken cancellationToken = default);
}

