using MediatR;
using Users.Application.DTOs;
using Users.Application.UseCases.Permissions.GetAllPermissions;

namespace Users.Application.UseCases.Permissions.GetAllPermissions;

public class GetAllPermissionsQueryHandler : IRequestHandler<GetAllPermissionsQuery, IEnumerable<PermissionDto>>
{
    // TODO: Injetar IPermissionRepository via construtor

    public async Task<IEnumerable<PermissionDto>> Handle(GetAllPermissionsQuery request, CancellationToken cancellationToken)
    {
        // TODO: Implementar lógica de busca
        return new List<PermissionDto>();
    }
}

