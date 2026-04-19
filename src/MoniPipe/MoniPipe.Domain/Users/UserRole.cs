namespace MoniPipe.Domain.Users;

/// <summary>The three realm roles exposed by Keycloak.</summary>
public enum UserRole
{
    Viewer = 0,
    Operator = 1,
    Admin = 2,
}
