using System;

namespace Domain.Entity;

public class Service : Historical
{
    public Guid ServiceId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }

    protected Service() { }

    public Service(string name, string? description = null, bool isActive = true) : base()
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name cannot be empty.", nameof(name));

        ServiceId = Guid.NewGuid();
        Name = name;
        Description = description;
        IsActive = isActive;
    }

    public void UpdateService(string name, string? description, bool isActive)
    {
        Name = name;
        Description = description;
        IsActive = isActive;
    }
}