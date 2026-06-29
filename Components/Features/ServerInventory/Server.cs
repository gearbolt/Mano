using System.ComponentModel.DataAnnotations;

public sealed class Server
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Host { get; set; } = string.Empty;

    [StringLength(200)]
    public string? HostName { get; set; }

    [StringLength(45)]
    public string? IPAddress { get; set; }

    public ICollection<UserServerAssignment> UserServerAssignments { get; set; } = [];

    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}