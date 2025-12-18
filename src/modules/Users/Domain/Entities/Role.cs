using Shared.Domain.Entities;

namespace Users.Domain.Entities;

public class Role : BaseEntity
{
    public string Code { get; set; } = string.Empty; // ADMIN, HR, SRS, DIRECTOR, etc.
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    // Navigation Properties
    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}

