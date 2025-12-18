using MediatR;
using Users.Application.DTOs;

namespace Users.Application.UseCases.Roles.GetRoleById;

public class GetRoleByIdQuery : IRequest<RoleDto>
{
    public Guid Id { get; set; }
}

