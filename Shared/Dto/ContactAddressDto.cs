namespace Shared.Dto;

public record ContactAddressDto
{
    public Guid Id;
    public required Guid ContactId;
    public required string Street;
    public required string City;
    public required string State;
    public required string PostalCode;
    public required string Country;
}