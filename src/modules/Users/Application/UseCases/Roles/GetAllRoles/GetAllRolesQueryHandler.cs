using MediatR;
using Users.Application.DTOs;
using Users.Application.UseCases.Roles.GetAllRoles;

namespace Users.Application.UseCases.Roles.GetAllRoles;

public class GetAllRolesQueryHandler : IRequestHandler<GetAllRolesQuery, IEnumerable<RoleDto>>
{
    // TODO: Injetar IRoleRepository via construtor

    public async Task<IEnumerable<RoleDto>> Handle(GetAllRolesQuery request, CancellationToken cancellationToken)
    {
        // TODO: Implementar lógica de busca
        return new List<RoleDto>();
    }
}

