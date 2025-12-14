namespace Shared.Dto;

public record InvoiceDto
{
    public required Guid InvoiceId;
    public required Guid ContactId;
    public required string InvoiceNumber;
    public required DateTime InvoiceDate;
    public required DateTime DueDate;
    public string? Notes;
    public required decimal TotalAmount;
};