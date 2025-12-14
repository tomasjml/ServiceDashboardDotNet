using Shared.Utils;

namespace Domain.Entity;

public class Contact : Historical
{
    public Contact(string firstName, string lastName, string email, string phoneNumber, string companyName)
    {
        if (string.IsNullOrWhiteSpace(firstName)) throw new ArgumentNullException(nameof(firstName));
        if (string.IsNullOrWhiteSpace(lastName)) throw new ArgumentNullException(nameof(lastName));
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentNullException(nameof(email));
        if (!EmailValidator.IsValid(email)) throw new ArgumentException("Invalid email", nameof(email));

        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        CompanyName = companyName;
    }
    
    public Guid Id { get; private set; } = Guid.NewGuid(); 
    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public string PhoneNumber { get; private set; }
    public string CompanyName { get; private set;  }
}