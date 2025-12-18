using MediatR;
using Users.Application.DTOs;

namespace Users.Application.UseCases.Roles.UpdateRole;

public class UpdateRoleCommand : IRequest<RoleDto>
{
    public Guid Id { get; set; }
    public UpdateRoleDto Dto { get; set; } = null!;
}

