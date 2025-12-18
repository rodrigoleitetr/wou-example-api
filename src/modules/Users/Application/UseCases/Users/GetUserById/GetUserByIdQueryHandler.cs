using MediatR;
using Users.Application.DTOs;

namespace Users.Application.UseCases.Users.GetUserById;

public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserDto>
{
    // TODO: Injetar IUserRepository via construtor

    public async Task<UserDto> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        // TODO: Implementar lógica de busca por ID
        throw new NotImplementedException();
    }
}

