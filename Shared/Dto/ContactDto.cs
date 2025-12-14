namespace Shared.Dto;

public record ContactDto
{
    public Guid Id;
    public required string FirstName;
    public required string LastName;
    public required string Email;
    public string? PhoneNumber;
    public string? CompanyName;
}