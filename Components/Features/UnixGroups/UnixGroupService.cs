using Microsoft.EntityFrameworkCore;

public sealed class UnixGroupService(IDbContextFactory<ManoServerInventoryDbContext> dbContextFactory)
{
    public async Task<IReadOnlyList<UnixGroup>> ListAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.UnixGroups
            .AsNoTracking()
            .OrderBy(value => value.GroupName)
            .ToListAsync(cancellationToken);
    }

    public async Task<(bool Success, string? Error)> CreateAsync(string groupName, int groupId, CancellationToken cancellationToken = default)
    {
        var validation = ValidateInputs(groupName, groupId);
        if (!validation.Success)
        {
            return (false, validation.Error);
        }

        var normalizedGroupName = validation.GroupName!;

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var groupNameExists = await db.UnixGroups
            .AnyAsync(value => value.GroupName == normalizedGroupName, cancellationToken);
        if (groupNameExists)
        {
            return (false, "Group name already exists.");
        }

        var groupIdExists = await db.UnixGroups
            .AnyAsync(value => value.GroupId == groupId, cancellationToken);
        if (groupIdExists)
        {
            return (false, "Group ID already exists.");
        }

        db.UnixGroups.Add(new UnixGroup
        {
            GroupName = normalizedGroupName,
            GroupId = groupId
        });

        await db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(int unixGroupId, string groupName, int groupId, CancellationToken cancellationToken = default)
    {
        var validation = ValidateInputs(groupName, groupId);
        if (!validation.Success)
        {
            return (false, validation.Error);
        }

        var normalizedGroupName = validation.GroupName!;

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var unixGroup = await db.UnixGroups
            .FirstOrDefaultAsync(value => value.Id == unixGroupId, cancellationToken);
        if (unixGroup is null)
        {
            return (false, "Unix group no longer exists.");
        }

        var groupNameExists = await db.UnixGroups
            .AnyAsync(value => value.Id != unixGroupId && value.GroupName == normalizedGroupName, cancellationToken);
        if (groupNameExists)
        {
            return (false, "Group name already exists.");
        }

        var groupIdExists = await db.UnixGroups
            .AnyAsync(value => value.Id != unixGroupId && value.GroupId == groupId, cancellationToken);
        if (groupIdExists)
        {
            return (false, "Group ID already exists.");
        }

        unixGroup.GroupName = normalizedGroupName;
        unixGroup.GroupId = groupId;

        await db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task DeleteAsync(int unixGroupId, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var unixGroup = await db.UnixGroups
            .FirstOrDefaultAsync(value => value.Id == unixGroupId, cancellationToken);
        if (unixGroup is null)
        {
            return;
        }

        db.UnixGroups.Remove(unixGroup);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static (bool Success, string? Error, string? GroupName) ValidateInputs(string groupName, int groupId)
    {
        var normalizedGroupName = groupName.Trim();
        if (string.IsNullOrWhiteSpace(normalizedGroupName))
        {
            return (false, "Group name is required.", null);
        }

        if (groupId < 0)
        {
            return (false, "Group ID must be 0 or greater.", null);
        }

        return (true, null, normalizedGroupName);
    }
}
