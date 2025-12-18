using MediatR;
using Users.Application.DTOs;

namespace Users.Application.UseCases.Users.CreateUser;

public class CreateUserCommand : IRequest<UserDto>
{
    public CreateUserDto Dto { get; set; } = null!;
}

