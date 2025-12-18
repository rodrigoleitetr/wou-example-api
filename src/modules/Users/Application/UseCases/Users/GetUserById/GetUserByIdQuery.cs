using MediatR;
using Users.Application.DTOs;

namespace Users.Application.UseCases.Users.GetUserById;

public class GetUserByIdQuery : IRequest<UserDto>
{
    public Guid Id { get; set; }
}

