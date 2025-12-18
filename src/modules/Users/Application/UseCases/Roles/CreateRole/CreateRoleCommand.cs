using MediatR;
using Users.Application.DTOs;

namespace Users.Application.UseCases.Roles.CreateRole;

public class CreateRoleCommand : IRequest<RoleDto>
{
    public CreateRoleDto Dto { get; set; } = null!;
}

