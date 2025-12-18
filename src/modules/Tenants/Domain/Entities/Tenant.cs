using Shared.Domain.Entities;

namespace Tenants.Domain.Entities;

public class Tenant : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string DbHost { get; set; } = string.Empty;
    public int DbPort { get; set; }
    public string DbName { get; set; } = string.Empty;
    public string SecretName { get; set; } = string.Empty; // Nome do secret no AWS/Key Vault para credenciais
}

