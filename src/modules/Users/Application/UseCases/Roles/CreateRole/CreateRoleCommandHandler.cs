using MediatR;
using Users.Application.DTOs;
using Users.Application.UseCases.Roles.CreateRole;

namespace Users.Application.UseCases.Roles.CreateRole;

public class CreateRoleCommandHandler : IRequestHandler<CreateRoleCommand, RoleDto>
{
    // TODO: Injetar IRoleRepository via construtor

    public async Task<RoleDto> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        // TODO: Implementar lógica de criação
        throw new NotImplementedException();
    }
}

