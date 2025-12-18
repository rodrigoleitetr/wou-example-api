using MediatR;
using Tenants.Application.DTOs;
using Tenants.Application.UseCases.GetTenantById;

namespace Tenants.Application.UseCases.GetTenantById;

public class GetTenantByIdQueryHandler : IRequestHandler<GetTenantByIdQuery, TenantDto>
{
    // TODO: Injetar ITenantRepository via construtor

    public async Task<TenantDto> Handle(GetTenantByIdQuery request, CancellationToken cancellationToken)
    {
        // TODO: Implementar lógica de busca por ID
        throw new NotImplementedException();
    }
}

