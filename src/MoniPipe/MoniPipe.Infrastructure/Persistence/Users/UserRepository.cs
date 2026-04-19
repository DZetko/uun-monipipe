using MongoDB.Driver;
using MoniPipe.Domain.Users;

namespace MoniPipe.Infrastructure.Persistence.Users;

public sealed class UserRepository : IUserRepository
{
    private readonly MongoContext _context;

    public UserRepository(MongoContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByKeycloakSubAsync(string keycloakSub, CancellationToken cancellationToken)
    {
        var doc = await _context.Users.Find(u => u.KeycloakSub == keycloakSub).FirstOrDefaultAsync(cancellationToken);
        return doc is null ? null : User.Rehydrate(doc.Id, doc.KeycloakSub, doc.Email, doc.Roles, doc.FirstSeenAt, doc.LastSeenAt);
    }

    public Task SaveAsync(User user, CancellationToken cancellationToken)
    {
        var doc = new UserDocument
        {
            Id = user.Id,
            KeycloakSub = user.KeycloakSub,
            Email = user.Email,
            Roles = [.. user.Roles],
            FirstSeenAt = user.FirstSeenAt,
            LastSeenAt = user.LastSeenAt,
        };
        return _context.Users.ReplaceOneAsync(
            u => u.Id == user.Id,
            doc,
            new ReplaceOptions { IsUpsert = true },
            cancellationToken);
    }
}
