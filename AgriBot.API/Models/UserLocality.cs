using System;

public class UserLocality
{
    public int Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public int LocalityId { get; set; }
    public Locality Locality { get; set; } = null!;
    public DateTime AssignedAt { get; set; }
}
