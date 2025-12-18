namespace Tenants.Application.DTOs;

public class CreateTenantDto
{
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string DbHost { get; set; } = string.Empty;
    public int DbPort { get; set; }
    public string DbName { get; set; } = string.Empty;
    public string SecretName { get; set; } = string.Empty;
}

