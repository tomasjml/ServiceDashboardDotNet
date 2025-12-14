namespace Shared.Dto;

public record ServiceDto
{
    public required Guid ServiceId;
    public required string Name;
    public string? Description;
    public required bool IsActive;
};