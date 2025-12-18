using MediatR;
using Users.Application.DTOs;

namespace Users.Application.UseCases.Permissions.UpdatePermission;

public class UpdatePermissionCommand : IRequest<PermissionDto>
{
    public Guid Id { get; set; }
    public UpdatePermissionDto Dto { get; set; } = null!;
}

