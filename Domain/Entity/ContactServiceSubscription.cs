namespace Domain.Entity;

public class ContactServiceSubscription : Historical
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid ContactId { get; private set; }
    public Guid ServiceId { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime? EndDate { get; private set; }
    
    protected ContactServiceSubscription() {}
    
    // Public constructor enforces invariants and initializes immutable-ish state
    public ContactServiceSubscription(Guid contactId, Guid serviceId, DateTime? startDate = null, DateTime? endDate = null)
    {
        if (contactId == Guid.Empty) throw new ArgumentException("ContactId must not be empty.", nameof(contactId));

        Id = Guid.NewGuid();
        ContactId = contactId;
        ServiceId = serviceId;
        StartDate = startDate ?? DateTime.UtcNow;
        EndDate = endDate ?? DateTime.UtcNow.AddYears(1);
    }
}