namespace Domain.Entity;

public class Historical
{
    public DateTime createdAt { get; private set;  }
    public string createdBy { get; private set; } = null!;
    public DateTime updatedAt { get; set;  }
    public string updatedBy { get; set; } = null!;
    
    protected Historical() {}
    
    public Historical(string createdBy)
    {
        var now = DateTime.UtcNow;
        this.createdAt = now;
        this.createdBy = createdBy;
        this.updatedAt = now;
        this.updatedBy = createdBy;
    }
}