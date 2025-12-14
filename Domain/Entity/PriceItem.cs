using System;

namespace Domain.Entity;

public class PriceItem : Historical
{
    public Guid PriceItemId { get; private set; }
    public Guid PriceListId { get; private set; }
    public Guid? ServiceId { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public decimal Amount { get; private set; }

    protected PriceItem() { }

    public PriceItem(Guid priceListId, string description, decimal amount, Guid? serviceId = null) : base()
    {
        if (priceListId == Guid.Empty) throw new ArgumentException("PriceListId must not be empty.", nameof(priceListId));
        if (string.IsNullOrWhiteSpace(description)) throw new ArgumentException("Description cannot be empty.", nameof(description));

        PriceItemId = Guid.NewGuid();
        PriceListId = priceListId;
        ServiceId = serviceId;
        Description = description;
        Amount = amount;
    }

    public void UpdateAmount(decimal newAmount)
    {
        Amount = newAmount;
    }
}