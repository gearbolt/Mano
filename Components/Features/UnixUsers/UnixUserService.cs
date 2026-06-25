using Microsoft.EntityFrameworkCore;

public sealed class UnixUserService(IDbContextFactory<ManoServerInventoryDbContext> dbContextFactory)
{
    public async Task<IReadOnlyList<UnixUserListItem>> ListAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var users = await db.UnixUsers
            .AsNoTracking()
            .Include(value => value.DefaultGroup)
            .Include(value => value.GroupMemberships)
                .ThenInclude(value => value.UnixGroup)
            .Include(value => value.SshPublicKeys)
            .OrderBy(value => value.Username)
            .ToListAsync(cancellationToken);

        return users.Select(value => new UnixUserListItem
        {
            Id = value.Id,
            Username = value.Username,
            UserId = value.UserId,
            DefaultGroupId = value.DefaultGroupId,
            DefaultGroupName = value.DefaultGroup?.GroupName ?? "-",
            Groups = value.GroupMemberships
                .Where(groupMembership => groupMembership.UnixGroup is not null)
                .Select(groupMembership => new UnixGroupAssignment
                {
                    GroupId = groupMembership.UnixGroupId,
                    GroupName = groupMembership.UnixGroup!.GroupName
                })
                .OrderBy(group => group.GroupName)
                .ToList(),
            SshPublicKeys = value.SshPublicKeys
                .Select(sshPublicKey => sshPublicKey.PublicKey)
                .OrderBy(value => value)
                .ToList(),
            CreatedUtc = value.CreatedUtc
        }).ToList();
    }

    public async Task<IReadOnlyList<UnixGroup>> ListGroupsAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.UnixGroups
            .AsNoTracking()
            .OrderBy(value => value.GroupName)
            .ToListAsync(cancellationToken);
    }

    public async Task<(bool Success, string? Error)> CreateAsync(string username, int userId, int defaultGroupId, IEnumerable<int> groupIds, IEnumerable<string> sshPublicKeys, CancellationToken cancellationToken = default)
    {
        var validation = ValidateInputs(username, userId, defaultGroupId);
        if (!validation.Success)
        {
            return (false, validation.Error);
        }

        var normalizedUsername = validation.Username!;
        var normalizedGroupIds = NormalizeGroupIds(groupIds, defaultGroupId);
        var normalizedSshPublicKeys = NormalizeSshPublicKeys(sshPublicKeys);

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var usernameExists = await db.UnixUsers
            .AnyAsync(value => value.Username == normalizedUsername, cancellationToken);
        if (usernameExists)
        {
            return (false, "Username already exists.");
        }

        var userIdExists = await db.UnixUsers
            .AnyAsync(value => value.UserId == userId, cancellationToken);
        if (userIdExists)
        {
            return (false, "User ID already exists.");
        }

        var groupsAreValid = await ValidateGroupsAsync(db, normalizedGroupIds, defaultGroupId, cancellationToken);
        if (!groupsAreValid.Success)
        {
            return groupsAreValid;
        }

        var unixUser = new UnixUser
        {
            Username = normalizedUsername,
            UserId = userId,
            DefaultGroupId = defaultGroupId,
            GroupMemberships = normalizedGroupIds
                .Select(groupId => new UnixUserGroupMembership
                {
                    UnixGroupId = groupId
                })
                .ToList(),
            SshPublicKeys = normalizedSshPublicKeys
                .Select(sshPublicKey => new UnixUserSshPublicKey
                {
                    PublicKey = sshPublicKey
                })
                .ToList()
        };

        db.UnixUsers.Add(unixUser);
        await db.SaveChangesAsync(cancellationToken);

        return (true, null);
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(int unixUserId, string username, int userId, int defaultGroupId, IEnumerable<int> groupIds, IEnumerable<string> sshPublicKeys, CancellationToken cancellationToken = default)
    {
        var validation = ValidateInputs(username, userId, defaultGroupId);
        if (!validation.Success)
        {
            return (false, validation.Error);
        }

        var normalizedUsername = validation.Username!;
        var normalizedGroupIds = NormalizeGroupIds(groupIds, defaultGroupId);
        var normalizedSshPublicKeys = NormalizeSshPublicKeys(sshPublicKeys);

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var unixUser = await db.UnixUsers
            .Include(value => value.GroupMemberships)
            .Include(value => value.SshPublicKeys)
            .FirstOrDefaultAsync(value => value.Id == unixUserId, cancellationToken);
        if (unixUser is null)
        {
            return (false, "Unix user no longer exists.");
        }

        var usernameExists = await db.UnixUsers
            .AnyAsync(value => value.Id != unixUserId && value.Username == normalizedUsername, cancellationToken);
        if (usernameExists)
        {
            return (false, "Username already exists.");
        }

        var userIdExists = await db.UnixUsers
            .AnyAsync(value => value.Id != unixUserId && value.UserId == userId, cancellationToken);
        if (userIdExists)
        {
            return (false, "User ID already exists.");
        }

        var groupsAreValid = await ValidateGroupsAsync(db, normalizedGroupIds, defaultGroupId, cancellationToken);
        if (!groupsAreValid.Success)
        {
            return groupsAreValid;
        }

        unixUser.Username = normalizedUsername;
        unixUser.UserId = userId;
        unixUser.DefaultGroupId = defaultGroupId;

        var existingGroupIds = unixUser.GroupMemberships
            .Select(value => value.UnixGroupId)
            .ToHashSet();

        var membershipsToRemove = unixUser.GroupMemberships
            .Where(value => !normalizedGroupIds.Contains(value.UnixGroupId))
            .ToList();

        foreach (var membership in membershipsToRemove)
        {
            unixUser.GroupMemberships.Remove(membership);
        }

        var membershipsToAdd = normalizedGroupIds
            .Where(value => !existingGroupIds.Contains(value));

        foreach (var groupId in membershipsToAdd)
        {
            unixUser.GroupMemberships.Add(new UnixUserGroupMembership
            {
                UnixGroupId = groupId
            });
        }

        unixUser.SshPublicKeys.Clear();
        foreach (var sshPublicKey in normalizedSshPublicKeys)
        {
            unixUser.SshPublicKeys.Add(new UnixUserSshPublicKey
            {
                PublicKey = sshPublicKey
            });
        }

        await db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task DeleteAsync(int unixUserId, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var unixUser = await db.UnixUsers
            .FirstOrDefaultAsync(value => value.Id == unixUserId, cancellationToken);
        if (unixUser is null)
        {
            return;
        }

        db.UnixUsers.Remove(unixUser);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static (bool Success, string? Error, string? Username) ValidateInputs(string username, int userId, int defaultGroupId)
    {
        var normalizedUsername = username.Trim();
        if (string.IsNullOrWhiteSpace(normalizedUsername))
        {
            return (false, "Username is required.", null);
        }

        if (userId < 0)
        {
            return (false, "User ID must be 0 or greater.", null);
        }

        if (defaultGroupId <= 0)
        {
            return (false, "Default group is required.", null);
        }

        return (true, null, normalizedUsername);
    }

    private static HashSet<int> NormalizeGroupIds(IEnumerable<int> groupIds, int defaultGroupId)
    {
        var normalizedGroupIds = groupIds
            .Where(value => value > 0)
            .ToHashSet();

        normalizedGroupIds.Add(defaultGroupId);
        return normalizedGroupIds;
    }

    private static List<string> NormalizeSshPublicKeys(IEnumerable<string> sshPublicKeys)
    {
        return sshPublicKeys
            .Select(value => value.Trim())
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Distinct(StringComparer.Ordinal)
            .ToList();
    }

    private static async Task<(bool Success, string? Error)> ValidateGroupsAsync(
        ManoServerInventoryDbContext db,
        HashSet<int> groupIds,
        int defaultGroupId,
        CancellationToken cancellationToken)
    {
        var existingGroupIds = await db.UnixGroups
            .Where(value => groupIds.Contains(value.Id))
            .Select(value => value.Id)
            .ToListAsync(cancellationToken);

        if (existingGroupIds.Count != groupIds.Count)
        {
            return (false, "One or more selected groups no longer exist.");
        }

        if (!existingGroupIds.Contains(defaultGroupId))
        {
            return (false, "Default group no longer exists.");
        }

        return (true, null);
    }

    public sealed class UnixUserListItem
    {
        public int Id { get; init; }

        public string Username { get; init; } = string.Empty;

        public int UserId { get; init; }

        public int DefaultGroupId { get; init; }

        public string DefaultGroupName { get; init; } = string.Empty;

        public IReadOnlyList<UnixGroupAssignment> Groups { get; init; } = [];

        public IReadOnlyList<string> SshPublicKeys { get; init; } = [];

        public DateTime CreatedUtc { get; init; }
    }

    public sealed class UnixGroupAssignment
    {
        public int GroupId { get; init; }

        public string GroupName { get; init; } = string.Empty;
    }
}
