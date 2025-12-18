using MediatR;
using Users.Application.DTOs;

namespace Users.Application.UseCases.Permissions.CreatePermission;

public class CreatePermissionCommand : IRequest<PermissionDto>
{
    public CreatePermissionDto Dto { get; set; } = null!;
}

