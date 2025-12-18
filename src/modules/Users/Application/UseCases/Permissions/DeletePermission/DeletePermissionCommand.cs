using MediatR;

namespace Users.Application.UseCases.Permissions.DeletePermission;

public class DeletePermissionCommand : IRequest<bool>
{
    public Guid Id { get; set; }
}

