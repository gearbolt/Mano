## Plan: Fresh server-user design

We are resetting the design around three core concepts: users, groups, and servers. Servers should stand on their own, users should have one default group when created, and server access should be assigned directly to users.

**Goals**
- Keep servers independent from Unix groups.
- Allow a user to be assigned to multiple servers.
- Track when a server was added to or removed from a user.
- Support servers with a host name when available, and a fallback identifier when it is not.

**Proposed model**
1. Keep `UnixGroups` and `UnixUsers`, but treat the user’s default group as a required creation rule rather than a server permission rule.
2. Keep `Servers` as a standalone entity with fields for `HostName` when available, `IPAddress` when available, and a separate required stable identifier for tracking when host name is missing.
3. Add a `UserServerAssignments` table for the current relationship between a user and a server.
4. Add assignment history so add/remove events are preserved with timestamps. That can be a separate `UserServerAssignmentEvents` table or equivalent audit columns if the design stays simple.

**Implementation steps**
1. Remove the old server-to-group dependency and any UI or service code that implies servers belong to groups.
2. Redesign the server model to support host name, IP address, and a fallback identifier for servers that do not yet have a host name.
3. Add the user-to-server assignment model, with timestamps for when the assignment was created and ended.
4. Decide whether assignment history should be stored as one active row plus a history table, or as append-only events. Prefer the simplest model that still preserves add/remove dates.
5. Update the server and user feature pages so server assignments can be managed from the user side or from a shared assignment screen.
6. Create a clean migration path that drops obsolete tables and columns only after the new model is in place.

**Behavior rules**
- A user must always have one default group at creation time.
- Server access comes from direct user-to-server assignment, not from group membership.
- A server can be assigned to many users.
- A user can be assigned to many servers.
- If a server has no host name yet, the fallback identifier must still let us track it reliably.

**Verification**
1. Create a user and confirm a default group is required.
2. Assign and remove a server from a user and confirm both timestamps are recorded.
3. Confirm a server with no host name can still be uniquely tracked.
4. Confirm the schema no longer depends on server-to-group relationships.

**Notes**
- This is a redesign, not a small refactor.
- It is acceptable to delete unneeded code and database tables as part of the reset.
- Keep the new model minimal and explicit so the access rules stay obvious.
