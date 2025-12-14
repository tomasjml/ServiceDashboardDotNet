using System;

namespace Domain.Entity;

public class InvoiceItem : Historical
{
    public Guid InvoiceItemId { get; private set; }
    public Guid InvoiceId { get; private set; }
    public Guid ServiceId { get; private set; }
    public int Quantity { get; private set; }
    public decimal UnitPriceSnapshot { get; private set; }
    public decimal LineTotal { get; private set; }
    public string? Description { get; private set; }

    protected InvoiceItem() { }

    public InvoiceItem(Guid invoiceId, Guid serviceId, int quantity, decimal unitPriceSnapshot, string? description = null) : base()
    {
        if (invoiceId == Guid.Empty) throw new ArgumentException("InvoiceId must not be empty.", nameof(invoiceId));
        if (serviceId == Guid.Empty) throw new ArgumentException("ServiceId must not be empty.", nameof(serviceId));
        if (quantity <= 0) throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));

        InvoiceItemId = Guid.NewGuid();
        InvoiceId = invoiceId;
        ServiceId = serviceId;
        Quantity = quantity;
        UnitPriceSnapshot = unitPriceSnapshot;
        LineTotal = quantity * unitPriceSnapshot;
        Description = description;
    }
}