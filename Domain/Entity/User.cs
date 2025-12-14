using System;
using System.Collections.Generic;

namespace Domain.Entity;

public class User : Historical
{
    public Guid UserId { get; private set; }
    public string Username { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public ICollection<Guid> UserRoleIds { get; private set; } = new List<Guid>();

    protected User() { }

    public User(string username, string email, string passwordHash, ICollection<Guid> userRoleIds) : base()
    {
        UserId = Guid.NewGuid();
        Username = username;
        Email = email;
        PasswordHash = passwordHash;
        UserRoleIds = userRoleIds ?? new List<Guid>();
    }
}