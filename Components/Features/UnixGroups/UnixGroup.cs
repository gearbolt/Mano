using System.ComponentModel.DataAnnotations;

public sealed class UnixGroup
{
    public int Id { get; set; }

    [Required]
    [StringLength(64)]
    public string GroupName { get; set; } = string.Empty;

    public int GroupId { get; set; }

    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}
