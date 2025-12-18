using MediatR;
using Users.Application.UseCases.Permissions.DeletePermission;

namespace Users.Application.UseCases.Permissions.DeletePermission;

public class DeletePermissionCommandHandler : IRequestHandler<DeletePermissionCommand, bool>
{
    // TODO: Injetar IPermissionRepository via construtor

    public async Task<bool> Handle(DeletePermissionCommand request, CancellationToken cancellationToken)
    {
        // TODO: Implementar lógica de exclusão
        throw new NotImplementedException();
    }
}

