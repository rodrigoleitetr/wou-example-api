using Shared.Infrastructure.Tenant;

namespace API.Middlewares;

/// <summary>
/// Middleware que resolve o tenant da requisição HTTP
/// Pode resolver via header, claim JWT, subdomain, etc.
/// </summary>
public class TenantResolutionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TenantResolutionMiddleware> _logger;

    public TenantResolutionMiddleware(
        RequestDelegate next,
        ILogger<TenantResolutionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(
        HttpContext context,
        ITenantContextAccessor tenantContextAccessor,
        ITenantStore tenantStore)
    {
        var tenantContext = new TenantContext();

        // Estratégia 1: Resolver via header "X-Tenant-Id" ou "X-Tenant-Name"
        var tenantIdHeader = context.Request.Headers["X-Tenant-Id"].FirstOrDefault();
        var tenantNameHeader = context.Request.Headers["X-Tenant-Name"].FirstOrDefault();

        if (!string.IsNullOrEmpty(tenantIdHeader) && Guid.TryParse(tenantIdHeader, out var tenantId))
        {
            tenantContext.TenantId = tenantId;
        }
        else if (!string.IsNullOrEmpty(tenantNameHeader))
        {
            // Buscar tenant por nome
            var tenant = await tenantStore.GetTenantByNameAsync(tenantNameHeader);
            if (tenant != null)
            {
                tenantContext.TenantId = tenant.Id;
                tenantContext.TenantName = tenantNameHeader;
            }
        }
        else
        {
            // Estratégia 2: Resolver via claim JWT (se autenticação estiver implementada)
            var tenantIdClaim = context.User?.FindFirst("tenant_id")?.Value;
            if (!string.IsNullOrEmpty(tenantIdClaim) && Guid.TryParse(tenantIdClaim, out var tenantIdFromClaim))
            {
                tenantContext.TenantId = tenantIdFromClaim;
            }
            else
            {
                // Estratégia 3: Resolver via subdomain
                var host = context.Request.Host.Host;
                var subdomain = ExtractSubdomain(host);
                if (!string.IsNullOrEmpty(subdomain))
                {
                    var tenant = await tenantStore.GetTenantByNameAsync(subdomain);
                    if (tenant != null)
                    {
                        tenantContext.TenantId = tenant.Id;
                        tenantContext.TenantName = subdomain;
                    }
                }
            }
        }

        // Definir o contexto do tenant para esta requisição
        tenantContextAccessor.SetTenantContext(tenantContext);

        if (!tenantContext.IsResolved)
        {
            _logger.LogWarning("Tenant não foi resolvido para a requisição {Path}", context.Request.Path);
            // Opcional: retornar erro 400 se tenant for obrigatório
            // context.Response.StatusCode = 400;
            // await context.Response.WriteAsync("Tenant não identificado");
            // return;
        }

        await _next(context);
    }

    private string? ExtractSubdomain(string host)
    {
        // Extrair subdomain do host
        // Exemplo: tenant1.example.com -> tenant1
        var parts = host.Split('.');
        if (parts.Length > 2)
        {
            return parts[0];
        }
        return null;
    }
}

