using MediatR;
using Users.Application.DTOs;
using Users.Application.UseCases.Permissions.UpdatePermission;

namespace Users.Application.UseCases.Permissions.UpdatePermission;

public class UpdatePermissionCommandHandler : IRequestHandler<UpdatePermissionCommand, PermissionDto>
{
    // TODO: Injetar IPermissionRepository via construtor

    public async Task<PermissionDto> Handle(UpdatePermissionCommand request, CancellationToken cancellationToken)
    {
        // TODO: Implementar lógica de atualização
        throw new NotImplementedException();
    }
}

