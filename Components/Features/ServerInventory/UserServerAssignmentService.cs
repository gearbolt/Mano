using Microsoft.EntityFrameworkCore;

public sealed class UserServerAssignmentService(IDbContextFactory<ManoServerInventoryDbContext> dbContextFactory)
{
    public async Task<IReadOnlyList<UserServerAssignmentHistoryItem>> ListHistoryAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.UserServerAssignments
            .AsNoTracking()
            .Include(value => value.UnixUser)
            .Include(value => value.Server)
            .OrderByDescending(value => value.AssignedUtc)
            .Select(value => new UserServerAssignmentHistoryItem
            {
                Id = value.Id,
                UnixUserId = value.UnixUserId,
                Username = value.UnixUser != null ? value.UnixUser.Username : "-",
                UserId = value.UnixUser != null ? value.UnixUser.UserId : 0,
                ServerId = value.ServerId,
                Host = value.Server != null ? value.Server.Host : "-",
                HostName = value.Server != null ? value.Server.HostName : null,
                IPAddress = value.Server != null ? value.Server.IPAddress : null,
                AssignedUtc = value.AssignedUtc,
                RemovedUtc = value.RemovedUtc
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<UserServerAssignmentListItem>> ListActiveForUserAsync(int unixUserId, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.UserServerAssignments
            .AsNoTracking()
            .Where(value => value.UnixUserId == unixUserId && value.RemovedUtc == null)
            .Include(value => value.Server)
            .OrderBy(value => value.Server!.Host)
            .Select(value => new UserServerAssignmentListItem
            {
                Id = value.Id,
                UnixUserId = value.UnixUserId,
                ServerId = value.ServerId,
                Host = value.Server!.Host,
                HostName = value.Server!.HostName,
                IPAddress = value.Server!.IPAddress,
                AssignedUtc = value.AssignedUtc,
                RemovedUtc = value.RemovedUtc
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<(bool Success, string? Error)> AssignAsync(int unixUserId, int serverId, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var userExists = await db.UnixUsers.AnyAsync(value => value.Id == unixUserId, cancellationToken);
        if (!userExists)
        {
            return (false, "Unix user no longer exists.");
        }

        var serverExists = await db.Servers.AnyAsync(value => value.Id == serverId, cancellationToken);
        if (!serverExists)
        {
            return (false, "Server no longer exists.");
        }

        var activeAssignmentExists = await db.UserServerAssignments.AnyAsync(
            value => value.UnixUserId == unixUserId && value.ServerId == serverId && value.RemovedUtc == null,
            cancellationToken);
        if (activeAssignmentExists)
        {
            return (false, "Server is already assigned to this user.");
        }

        db.UserServerAssignments.Add(new UserServerAssignment
        {
            UnixUserId = unixUserId,
            ServerId = serverId,
            AssignedUtc = DateTime.UtcNow
        });

        await db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> RemoveAsync(int unixUserId, int serverId, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var assignment = await db.UserServerAssignments
            .FirstOrDefaultAsync(
                value => value.UnixUserId == unixUserId && value.ServerId == serverId && value.RemovedUtc == null,
                cancellationToken);
        if (assignment is null)
        {
            return (false, "Server is not currently assigned to this user.");
        }

        assignment.RemovedUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public sealed class UserServerAssignmentListItem
    {
        public int Id { get; init; }

        public int UnixUserId { get; init; }

        public int ServerId { get; init; }

        public string Host { get; init; } = string.Empty;

        public string? HostName { get; init; }

        public string? IPAddress { get; init; }

        public DateTime AssignedUtc { get; init; }

        public DateTime? RemovedUtc { get; init; }
    }

    public sealed class UserServerAssignmentHistoryItem
    {
        public int Id { get; init; }

        public int UnixUserId { get; init; }

        public string Username { get; init; } = string.Empty;

        public int UserId { get; init; }

        public int ServerId { get; init; }

        public string Host { get; init; } = string.Empty;

        public string? HostName { get; init; }

        public string? IPAddress { get; init; }

        public DateTime AssignedUtc { get; init; }

        public DateTime? RemovedUtc { get; init; }
    }
}