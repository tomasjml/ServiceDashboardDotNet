using System;

namespace Domain.Entity;

public class PriceList : Historical
{
    public Guid PriceListId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Currency { get; private set; } = string.Empty;
    public DateTime EffectiveFrom { get; private set; }
    public DateTime? EffectiveTo { get; private set; }

    protected PriceList() { }

    public PriceList(string name, string currency, DateTime? effectiveFrom = null, DateTime? effectiveTo = null) : base()
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name cannot be empty.", nameof(name));
        if (string.IsNullOrWhiteSpace(currency)) throw new ArgumentException("Currency cannot be empty.", nameof(currency));

        PriceListId = Guid.NewGuid();
        Name = name;
        Currency = currency;
        EffectiveFrom = effectiveFrom ?? DateTime.UtcNow;
        EffectiveTo = effectiveTo;
    }

    public void UpdateEffectiveDates(DateTime effectiveFrom, DateTime? effectiveTo)
    {
        EffectiveFrom = effectiveFrom;
        EffectiveTo = effectiveTo;
    }
}