using MediatR;
using Users.Application.DTOs;

namespace Users.Application.UseCases.Permissions.GetAllPermissions;

public class GetAllPermissionsQuery : IRequest<IEnumerable<PermissionDto>>
{
}

