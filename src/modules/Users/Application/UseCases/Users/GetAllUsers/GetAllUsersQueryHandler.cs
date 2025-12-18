using MediatR;
using Users.Application.DTOs;

namespace Users.Application.UseCases.Users.GetAllUsers;

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, IEnumerable<UserDto>>
{
    // TODO: Injetar IUserRepository via construtor

    public async Task<IEnumerable<UserDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        // TODO: Implementar lógica de busca
        return new List<UserDto>();
    }
}

