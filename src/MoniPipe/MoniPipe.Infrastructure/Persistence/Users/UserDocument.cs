using MongoDB.Bson.Serialization.Attributes;
using MoniPipe.Domain.Users;

namespace MoniPipe.Infrastructure.Persistence.Users;

public sealed class UserDocument
{
    [BsonId]
    public Guid Id { get; set; }
    public string KeycloakSub { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public List<UserRole> Roles { get; set; } = [];
    public DateTimeOffset FirstSeenAt { get; set; }
    public DateTimeOffset LastSeenAt { get; set; }
}
