using System;

namespace Domain.Entity;

public class ContactAddress : Historical
{
    public Guid AddressId { get; private set; }
    public Guid ContactId { get; private set; }
    public string AddressType { get; private set; } = string.Empty;
    public string Line1 { get; private set; } = string.Empty;
    public string? Line2 { get; private set; }
    public string City { get; private set; } = string.Empty;
    public string State { get; private set; } = string.Empty;
    public string PostalCode { get; private set; } = string.Empty;
    public string Country { get; private set; } = string.Empty;

    protected ContactAddress() { }

    public ContactAddress(Guid contactId, string addressType, string line1, string? line2, string city, string state, string postalCode, string country) : base()
    {
        if (contactId == Guid.Empty) throw new ArgumentException("ContactId must not be empty.", nameof(contactId));
        if (string.IsNullOrWhiteSpace(addressType)) throw new ArgumentException("AddressType cannot be empty.", nameof(addressType));
        if (string.IsNullOrWhiteSpace(line1)) throw new ArgumentException("Line1 cannot be empty.", nameof(line1));
        if (string.IsNullOrWhiteSpace(city)) throw new ArgumentException("City cannot be empty.", nameof(city));

        AddressId = Guid.NewGuid();
        ContactId = contactId;
        AddressType = addressType;
        Line1 = line1;
        Line2 = line2;
        City = city;
        State = state;
        PostalCode = postalCode;
        Country = country;
    }
}