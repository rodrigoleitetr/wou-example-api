using MediatR;
using Users.Application.DTOs;

namespace Users.Application.UseCases.Users.GetAllUsers;

public class GetAllUsersQuery : IRequest<IEnumerable<UserDto>>
{
}

