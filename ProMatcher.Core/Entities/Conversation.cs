namespace ProMatcher.Core.Entities;

public class Conversation
{
    public Guid Id { get; set; }
    public Guid? RequestId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid ProviderId { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public ServiceRequest Request { get; set; } = null!;
    public User Customer { get; set; } = null!;
    public User? Provider { get; set; } 
    public ICollection<Message> Messages { get; set; } = new List<Message>();
}
