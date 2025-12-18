using MediatR;
using Users.Application.DTOs;

namespace Users.Application.UseCases.Users.CreateUser;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
{
    // TODO: Injetar IUserRepository via construtor

    public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // TODO: Implementar lógica de criação
        throw new NotImplementedException();
    }
}

