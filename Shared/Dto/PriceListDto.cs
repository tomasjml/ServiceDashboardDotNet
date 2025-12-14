namespace Shared.Dto;

public record PriceListDto
{
    public required Guid PriceListId;
    public required string Name;
    public required string Currency;
    public required DateTime EffectiveFrom;
    public DateTime? EffectiveTo;
};