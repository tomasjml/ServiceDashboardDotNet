namespace Shared.Dto;

public record PriceItemDto
{
    public required Guid PriceItemId;
    public required Guid PriceListId;
    public Guid? ServiceId;
    public required string Description;
    public required decimal Amount;
};