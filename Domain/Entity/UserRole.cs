using System;

namespace Domain.Entity;

public class UserRole : Historical
{
    public Guid UserRoleId { get; private set; }
    public string RoleName { get; private set; } = string.Empty;

    protected UserRole() { }

    public UserRole(string roleName) : base()
    {
        if (string.IsNullOrWhiteSpace(roleName)) throw new ArgumentException("RoleName cannot be empty.", nameof(roleName));

        UserRoleId = Guid.NewGuid();
        RoleName = roleName;
    }
}