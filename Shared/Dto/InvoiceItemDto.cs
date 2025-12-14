namespace Shared.Dto;

public record InvoiceItemDto
{
    public required Guid InvoiceItemId;
    public required Guid InvoiceId;
    public required Guid ServiceId;
    public required int Quantity;
    public required decimal UnitPriceSnapshot;
    public required decimal LineTotal;
    public string? Description;
};