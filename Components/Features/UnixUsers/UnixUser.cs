using System.ComponentModel.DataAnnotations;

public sealed class UnixUser
{
    public int Id { get; set; }

    [Required]
    [StringLength(64)]
    public string Username { get; set; } = string.Empty;

    public int UserId { get; set; }

    public int DefaultGroupId { get; set; }

    public UnixGroup? DefaultGroup { get; set; }

    public ICollection<UnixUserGroupMembership> GroupMemberships { get; set; } = [];

    public ICollection<UserServerAssignment> ServerAssignments { get; set; } = [];

    public ICollection<UnixUserSshPublicKey> SshPublicKeys { get; set; } = [];

    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}
