using System.ComponentModel.DataAnnotations;

public sealed class UnixUserSshPublicKey
{
    public int Id { get; set; }

    public int UnixUserId { get; set; }

    public UnixUser? UnixUser { get; set; }

    [Required]
    [StringLength(8192)]
    public string PublicKey { get; set; } = string.Empty;

    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}
