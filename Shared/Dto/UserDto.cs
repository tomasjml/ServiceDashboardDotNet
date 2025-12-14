// filepath: c:\Users\jtmlm\RiderProjects\ServiceDashboard\Shared\Dto\UserDto.cs
using System;

namespace Shared.Dto;

public record UserDto
{
    public required Guid UserId;
    public required string DisplayName;
    public required string  Email;
    public string? ExternalObjectId;
    public DateTime CreatedAt;
    public DateTime UpdatedAt;
    public required ICollection<Guid> UserRoleIds;
}

