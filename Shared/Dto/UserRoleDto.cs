// File: Shared/Dto/UserRoleDto.cs
namespace Shared.Dto;

public record UserRoleDto
{
    public required Guid UserRoleId;
    public required string RoleName;
};