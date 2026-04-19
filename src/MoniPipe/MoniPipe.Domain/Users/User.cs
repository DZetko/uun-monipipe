using MoniPipe.Domain.Common;

namespace MoniPipe.Domain.Users;

/// <summary>
/// Aggregate root mirroring a Keycloak user. Synced on first authenticated request.
/// </summary>
public sealed class User : Entity
{
    public Guid Id { get; }
    public string KeycloakSub { get; }
    public string Email { get; private set; }
    public IReadOnlyList<UserRole> Roles { get; private set; }
    public DateTimeOffset FirstSeenAt { get; }
    public DateTimeOffset LastSeenAt { get; private set; }

    private User(Guid id, string keycloakSub, string email, IReadOnlyList<UserRole> roles, DateTimeOffset firstSeenAt, DateTimeOffset lastSeenAt)
    {
        Id = id;
        KeycloakSub = keycloakSub;
        Email = email;
        Roles = roles;
        FirstSeenAt = firstSeenAt;
        LastSeenAt = lastSeenAt;
    }

    public static User CreateFromClaims(string keycloakSub, string email, IReadOnlyList<UserRole> roles, DateTimeOffset now) =>
        new(Guid.NewGuid(), keycloakSub, email, roles, now, now);

    public static User Rehydrate(Guid id, string keycloakSub, string email, IReadOnlyList<UserRole> roles, DateTimeOffset firstSeenAt, DateTimeOffset lastSeenAt) =>
        new(id, keycloakSub, email, roles, firstSeenAt, lastSeenAt);

    public void UpdateFromClaims(string email, IReadOnlyList<UserRole> roles, DateTimeOffset now)
    {
        Email = email;
        Roles = roles;
        LastSeenAt = now;
    }
}
