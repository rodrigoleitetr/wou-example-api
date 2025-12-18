using MediatR;
using Users.Application.DTOs;
using Users.Application.UseCases.Roles.UpdateRole;

namespace Users.Application.UseCases.Roles.UpdateRole;

public class UpdateRoleCommandHandler : IRequestHandler<UpdateRoleCommand, RoleDto>
{
    // TODO: Injetar IRoleRepository via construtor

    public async Task<RoleDto> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
    {
        // TODO: Implementar lógica de atualização
        throw new NotImplementedException();
    }
}

