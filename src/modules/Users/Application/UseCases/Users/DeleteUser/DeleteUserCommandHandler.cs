using MediatR;

namespace Users.Application.UseCases.Users.DeleteUser;

public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, bool>
{
    // TODO: Injetar IUserRepository via construtor

    public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        // TODO: Implementar lógica de exclusão
        throw new NotImplementedException();
    }
}

