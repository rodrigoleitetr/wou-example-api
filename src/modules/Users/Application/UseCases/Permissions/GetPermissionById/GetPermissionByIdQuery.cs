using MediatR;
using Users.Application.DTOs;

namespace Users.Application.UseCases.Permissions.GetPermissionById;

public class GetPermissionByIdQuery : IRequest<PermissionDto>
{
    public Guid Id { get; set; }
}

