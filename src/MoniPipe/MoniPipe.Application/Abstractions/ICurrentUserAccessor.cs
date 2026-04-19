using MoniPipe.Domain.Users;

namespace MoniPipe.Application.Abstractions;

/// <summary>Exposes information about the currently authenticated user.</summary>
public interface ICurrentUserAccessor
{
    bool IsAuthenticated { get; }
    string? KeycloakSub { get; }
    string? Email { get; }
    IReadOnlyList<UserRole> Roles { get; }
}
