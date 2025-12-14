namespace Shared.Dto;

public record ContactServiceSubscriptionDto
{
    public required Guid Id;
    public required Guid ContactId;
    public required Guid ServiceId;
    public required DateTime StartDate;
    public required DateTime EndDate;
}