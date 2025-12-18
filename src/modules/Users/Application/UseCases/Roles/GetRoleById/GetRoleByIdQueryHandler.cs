using MediatR;
using Users.Application.DTOs;
using Users.Application.UseCases.Roles.GetRoleById;

namespace Users.Application.UseCases.Roles.GetRoleById;

public class GetRoleByIdQueryHandler : IRequestHandler<GetRoleByIdQuery, RoleDto>
{
    // TODO: Injetar IRoleRepository via construtor

    public async Task<RoleDto> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
    {
        // TODO: Implementar lógica de busca por ID
        throw new NotImplementedException();
    }
}

