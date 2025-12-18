using MediatR;
using Users.Application.DTOs;
using Users.Application.UseCases.Permissions.GetPermissionById;

namespace Users.Application.UseCases.Permissions.GetPermissionById;

public class GetPermissionByIdQueryHandler : IRequestHandler<GetPermissionByIdQuery, PermissionDto>
{
    // TODO: Injetar IPermissionRepository via construtor

    public async Task<PermissionDto> Handle(GetPermissionByIdQuery request, CancellationToken cancellationToken)
    {
        // TODO: Implementar lógica de busca por ID
        throw new NotImplementedException();
    }
}

