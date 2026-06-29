using System.Net;
using Microsoft.EntityFrameworkCore;

public sealed class ServerInventoryService(IDbContextFactory<ManoServerInventoryDbContext> dbContextFactory)
{
    public async Task<IReadOnlyList<Server>> ListAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.Servers
            .AsNoTracking()
            .OrderBy(value => value.Host)
            .ToListAsync(cancellationToken);
    }

    public async Task<(bool Success, string? Error)> CreateAsync(string host, string? hostName, string? ipAddress, CancellationToken cancellationToken = default)
    {
        var validation = ValidateInputs(host, hostName, ipAddress);
        if (!validation.Success)
        {
            return (false, validation.Error);
        }

        var normalizedHost = validation.Host!;
        var normalizedHostName = validation.HostName;
        var normalizedIpAddress = validation.IPAddress;

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var hostExists = await db.Servers
            .AnyAsync(value => value.Host == normalizedHost, cancellationToken);
        if (hostExists)
        {
            return (false, "Host already exists.");
        }

        db.Servers.Add(new Server
        {
            Host = normalizedHost,
            HostName = normalizedHostName,
            IPAddress = normalizedIpAddress
        });

        await db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(int serverId, string host, string? hostName, string? ipAddress, CancellationToken cancellationToken = default)
    {
        var validation = ValidateInputs(host, hostName, ipAddress);
        if (!validation.Success)
        {
            return (false, validation.Error);
        }

        var normalizedHost = validation.Host!;
        var normalizedHostName = validation.HostName;
        var normalizedIpAddress = validation.IPAddress;

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var server = await db.Servers
            .FirstOrDefaultAsync(value => value.Id == serverId, cancellationToken);
        if (server is null)
        {
            return (false, "Server no longer exists.");
        }

        var hostExists = await db.Servers
            .AnyAsync(value => value.Id != serverId && value.Host == normalizedHost, cancellationToken);
        if (hostExists)
        {
            return (false, "Host already exists.");
        }

        server.Host = normalizedHost;
        server.HostName = normalizedHostName;
        server.IPAddress = normalizedIpAddress;

        await db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }


    public async Task DeleteAsync(int serverId, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var server = await db.Servers
            .FirstOrDefaultAsync(value => value.Id == serverId, cancellationToken);
        if (server is null)
        {
            return;
        }

        db.Servers.Remove(server);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static (bool Success, string? Error, string? Host, string? HostName, string? IPAddress) ValidateInputs(string host, string? hostName, string? ipAddress)
    {
        var normalizedHost = host.Trim();
        if (string.IsNullOrWhiteSpace(normalizedHost))
        {
            return (false, "Host is required.", null, null, null);
        }

        string? normalizedHostName = null;
        if (!string.IsNullOrWhiteSpace(hostName))
        {
            normalizedHostName = hostName.Trim();
        }

        string? normalizedIpAddress = null;
        if (!string.IsNullOrWhiteSpace(ipAddress))
        {
            normalizedIpAddress = ipAddress.Trim();
            if (!IPAddress.TryParse(normalizedIpAddress, out _))
            {
                return (false, "IP address must be a valid IPv4 or IPv6 value.", null, null, null);
            }
        }

        return (true, null, normalizedHost, normalizedHostName, normalizedIpAddress);
    }
}