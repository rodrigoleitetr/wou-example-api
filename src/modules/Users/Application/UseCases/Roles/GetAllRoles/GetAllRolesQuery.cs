using MediatR;
using Users.Application.DTOs;

namespace Users.Application.UseCases.Roles.GetAllRoles;

public class GetAllRolesQuery : IRequest<IEnumerable<RoleDto>>
{
}

