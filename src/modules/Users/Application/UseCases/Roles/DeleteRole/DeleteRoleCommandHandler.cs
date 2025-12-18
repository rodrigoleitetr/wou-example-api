using MediatR;
using Users.Application.UseCases.Roles.DeleteRole;

namespace Users.Application.UseCases.Roles.DeleteRole;

public class DeleteRoleCommandHandler : IRequestHandler<DeleteRoleCommand, bool>
{
    // TODO: Injetar IRoleRepository via construtor

    public async Task<bool> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
    {
        // TODO: Implementar lógica de exclusão
        throw new NotImplementedException();
    }
}

