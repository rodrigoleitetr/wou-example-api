using MediatR;
using Tenants.Application.DTOs;

namespace Tenants.Application.UseCases.GetTenantById;

public class GetTenantByIdQuery : IRequest<TenantDto>
{
    public Guid Id { get; set; }
}

