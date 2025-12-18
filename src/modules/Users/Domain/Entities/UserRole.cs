using Shared.Domain.Entities;

namespace Users.Domain.Entities;

public class UserRole : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }

    // Navigation Properties
    public virtual User? User { get; set; }
    public virtual Role? Role { get; set; }
}

