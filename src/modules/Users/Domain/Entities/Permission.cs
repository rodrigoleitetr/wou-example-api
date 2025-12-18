using Shared.Domain.Entities;

namespace Users.Domain.Entities;

public class Permission : BaseEntity
{
    public string Code { get; set; } = string.Empty; // CREATE_CLIENT, UPDATE_CLIENT, ACCESS_DASHBOARD_X, etc.
    public string Description { get; set; } = string.Empty;

    // Navigation Properties
    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}

