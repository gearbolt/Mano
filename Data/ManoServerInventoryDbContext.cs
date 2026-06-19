using Microsoft.EntityFrameworkCore;

public sealed class ManoServerInventoryDbContext(DbContextOptions<ManoServerInventoryDbContext> options) : DbContext(options)
{
    public DbSet<Server> Servers => Set<Server>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var server = modelBuilder.Entity<Server>();

        server.ToTable("Servers");
        server.HasKey(value => value.Id);
        server.Property(value => value.Host).IsRequired().HasMaxLength(200);
        server.HasIndex(value => value.Host).IsUnique();
        server.Property(value => value.IPAddress).HasMaxLength(45);
        server.HasIndex(value => value.IPAddress);
        server.Property(value => value.CreatedUtc).IsRequired();
    }
}