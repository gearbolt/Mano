using Microsoft.EntityFrameworkCore;

public sealed class ManoServerInventoryDbContext(DbContextOptions<ManoServerInventoryDbContext> options) : DbContext(options)
{
    public DbSet<Server> Servers => Set<Server>();
    public DbSet<UnixGroup> UnixGroups => Set<UnixGroup>();
    public DbSet<UnixUser> UnixUsers => Set<UnixUser>();
    public DbSet<UnixUserGroupMembership> UnixUserGroupMemberships => Set<UnixUserGroupMembership>();
    public DbSet<UnixUserSshPublicKey> UnixUserSshPublicKeys => Set<UnixUserSshPublicKey>();
    public DbSet<UserServerAssignment> UserServerAssignments => Set<UserServerAssignment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var server = modelBuilder.Entity<Server>();

        server.ToTable("Servers");
        server.HasKey(value => value.Id);
        server.Property(value => value.Host).IsRequired().HasMaxLength(200);
        server.HasIndex(value => value.Host).IsUnique();
        server.Property(value => value.HostName).HasMaxLength(200);
        server.HasIndex(value => value.HostName);
        server.Property(value => value.IPAddress).HasMaxLength(45);
        server.HasIndex(value => value.IPAddress);
        server.Property(value => value.CreatedUtc).IsRequired();

        var unixGroup = modelBuilder.Entity<UnixGroup>();

        unixGroup.ToTable("UnixGroups");
        unixGroup.HasKey(value => value.Id);
        unixGroup.Property(value => value.GroupName).IsRequired().HasMaxLength(64);
        unixGroup.HasIndex(value => value.GroupName).IsUnique();
        unixGroup.Property(value => value.GroupId).IsRequired();
        unixGroup.HasIndex(value => value.GroupId).IsUnique();
        unixGroup.Property(value => value.CreatedUtc).IsRequired();

        var unixUser = modelBuilder.Entity<UnixUser>();

        unixUser.ToTable("UnixUsers");
        unixUser.HasKey(value => value.Id);
        unixUser.Property(value => value.Username).IsRequired().HasMaxLength(64);
        unixUser.HasIndex(value => value.Username).IsUnique();
        unixUser.Property(value => value.UserId).IsRequired();
        unixUser.HasIndex(value => value.UserId).IsUnique();
        unixUser.Property(value => value.DefaultGroupId).IsRequired();
        unixUser.Property(value => value.CreatedUtc).IsRequired();
        unixUser
            .HasOne(value => value.DefaultGroup)
            .WithMany()
            .HasForeignKey(value => value.DefaultGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        var unixUserGroupMembership = modelBuilder.Entity<UnixUserGroupMembership>();

        unixUserGroupMembership.ToTable("UnixUserGroupMemberships");
        unixUserGroupMembership.HasKey(value => new { value.UnixUserId, value.UnixGroupId });
        unixUserGroupMembership
            .HasOne(value => value.UnixUser)
            .WithMany(value => value.GroupMemberships)
            .HasForeignKey(value => value.UnixUserId)
            .OnDelete(DeleteBehavior.Cascade);
        unixUserGroupMembership
            .HasOne(value => value.UnixGroup)
            .WithMany()
            .HasForeignKey(value => value.UnixGroupId)
            .OnDelete(DeleteBehavior.Cascade);

        var unixUserSshPublicKey = modelBuilder.Entity<UnixUserSshPublicKey>();

        unixUserSshPublicKey.ToTable("UnixUserSshPublicKeys");
        unixUserSshPublicKey.HasKey(value => value.Id);
        unixUserSshPublicKey.Property(value => value.UnixUserId).IsRequired();
        unixUserSshPublicKey.Property(value => value.PublicKey).IsRequired().HasMaxLength(8192);
        unixUserSshPublicKey.Property(value => value.CreatedUtc).IsRequired();
        unixUserSshPublicKey.HasIndex(value => value.UnixUserId);
        unixUserSshPublicKey
            .HasOne(value => value.UnixUser)
            .WithMany(value => value.SshPublicKeys)
            .HasForeignKey(value => value.UnixUserId)
            .OnDelete(DeleteBehavior.Cascade);

        var userServerAssignment = modelBuilder.Entity<UserServerAssignment>();

        userServerAssignment.ToTable("UserServerAssignments");
        userServerAssignment.HasKey(value => value.Id);
        userServerAssignment.Property(value => value.UnixUserId).IsRequired();
        userServerAssignment.Property(value => value.ServerId).IsRequired();
        userServerAssignment.Property(value => value.AssignedUtc).IsRequired();
        userServerAssignment.Property(value => value.RemovedUtc);
        userServerAssignment.HasIndex(value => new { value.UnixUserId, value.ServerId, value.RemovedUtc });
        userServerAssignment.HasIndex(value => new { value.UnixUserId, value.ServerId })
            .IsUnique()
            .HasFilter("\"RemovedUtc\" IS NULL");
        userServerAssignment
            .HasOne(value => value.UnixUser)
            .WithMany(value => value.ServerAssignments)
            .HasForeignKey(value => value.UnixUserId)
            .OnDelete(DeleteBehavior.Cascade);
        userServerAssignment
            .HasOne(value => value.Server)
            .WithMany(value => value.UserServerAssignments)
            .HasForeignKey(value => value.ServerId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}