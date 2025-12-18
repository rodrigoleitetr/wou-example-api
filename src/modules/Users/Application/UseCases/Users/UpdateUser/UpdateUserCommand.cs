using MediatR;
using Users.Application.DTOs;

namespace Users.Application.UseCases.Users.UpdateUser;

public class UpdateUserCommand : IRequest<UserDto>
{
    public Guid Id { get; set; }
    public UpdateUserDto Dto { get; set; } = null!;
}

