using MediatR;
using Users.Application.DTOs;

namespace Users.Application.UseCases.Users.UpdateUser;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserDto>
{
    // TODO: Injetar IUserRepository via construtor

    public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        // TODO: Implementar lógica de atualização
        throw new NotImplementedException();
    }
}

