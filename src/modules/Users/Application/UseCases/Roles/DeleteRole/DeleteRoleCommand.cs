using MediatR;

namespace Users.Application.UseCases.Roles.DeleteRole;

public class DeleteRoleCommand : IRequest<bool>
{
    public Guid Id { get; set; }
}

