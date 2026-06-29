using System.ComponentModel.DataAnnotations;

public sealed class UserServerAssignment
{
    public int Id { get; set; }

    public int UnixUserId { get; set; }

    public UnixUser? UnixUser { get; set; }

    public int ServerId { get; set; }

    public Server? Server { get; set; }

    public DateTime AssignedUtc { get; set; } = DateTime.UtcNow;

    public DateTime? RemovedUtc { get; set; }
}