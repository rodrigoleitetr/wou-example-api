using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Shared.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // TODO: Registrar serviços da aplicação
        // - MediatR
        // - AutoMapper
        // - FluentValidation
        // - Outros serviços compartilhados

        return services;
    }
}

