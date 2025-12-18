namespace API.Middlewares;

public class AuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AuthenticationMiddleware> _logger;

    public AuthenticationMiddleware(
        RequestDelegate next,
        ILogger<AuthenticationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // TODO: Implementar lógica de autenticação
        // - Validar token JWT
        // - Extrair claims do usuário
        // - Adicionar informações do usuário ao contexto

        await _next(context);
    }
}

