using API.Middlewares;
using Shared.Application.Extensions;
using Shared.Infrastructure.Extensions;
using Tenants.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add Application Services
builder.Services.AddApplicationServices(builder.Configuration);

// Add Infrastructure Services (inclui serviços de Tenant core)
builder.Services.AddInfrastructureServices(builder.Configuration);

// Add Tenant Services (registra ITenantStore - implementação do módulo Tenants)
builder.Services.AddTenantServices(builder.Configuration);

// Add Health Checks
builder.Services.AddHealthChecks();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Tenant Resolution Middleware (deve vir antes de outros middlewares que precisam do tenant)
app.UseMiddleware<TenantResolutionMiddleware>();

// Global Error Handler Middleware
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

// Authentication Middleware (pode usar o tenant resolvido)
app.UseMiddleware<AuthenticationMiddleware>();

app.UseAuthorization();

app.MapControllers();

// Health Checks
app.MapHealthChecks("/health");

app.Run();

