namespace MoniPipe.Domain.Users;

public interface IUserRepository
{
    Task<User?> GetByKeycloakSubAsync(string keycloakSub, CancellationToken cancellationToken);
    Task SaveAsync(User user, CancellationToken cancellationToken);
}
