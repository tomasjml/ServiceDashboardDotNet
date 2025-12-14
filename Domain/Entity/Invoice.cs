using System;

namespace Domain.Entity;

public class Invoice : Historical
{
    public Guid InvoiceId { get; private set; }
    public Guid ContactId { get; private set; }
    public string InvoiceNumber { get; private set; } = string.Empty;
    public DateTime InvoiceDate { get; private set; }
    public DateTime DueDate { get; private set; }
    public string? Notes { get; private set; }
    public decimal TotalAmount { get; private set; }

    protected Invoice() { }

    public Invoice(Guid contactId, string invoiceNumber, DateTime invoiceDate, DateTime dueDate, decimal totalAmount, string? notes = null) : base()
    {
        if (contactId == Guid.Empty) throw new ArgumentException("ContactId must not be empty.", nameof(contactId));
        if (string.IsNullOrWhiteSpace(invoiceNumber)) throw new ArgumentException("InvoiceNumber cannot be empty.", nameof(invoiceNumber));

        InvoiceId = Guid.NewGuid();
        ContactId = contactId;
        InvoiceNumber = invoiceNumber;
        InvoiceDate = invoiceDate;
        DueDate = dueDate;
        TotalAmount = totalAmount;
        Notes = notes;
    }

    public void UpdateTotal(decimal newTotal)
    {
        TotalAmount = newTotal;
    }
}