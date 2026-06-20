public sealed class UnixUserGroupMembership
{
    public int UnixUserId { get; set; }

    public UnixUser? UnixUser { get; set; }

    public int UnixGroupId { get; set; }

    public UnixGroup? UnixGroup { get; set; }
}
