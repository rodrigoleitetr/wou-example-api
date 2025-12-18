using MediatR;
using Users.Application.DTOs;
using Users.Application.UseCases.Permissions.CreatePermission;

namespace Users.Application.UseCases.Permissions.CreatePermission;

public class CreatePermissionCommandHandler : IRequestHandler<CreatePermissionCommand, PermissionDto>
{
    // TODO: Injetar IPermissionRepository via construtor

    public async Task<PermissionDto> Handle(CreatePermissionCommand request, CancellationToken cancellationToken)
    {
        // TODO: Implementar lógica de criação
        throw new NotImplementedException();
    }
}

