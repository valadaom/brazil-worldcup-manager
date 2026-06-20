namespace FootballTeamManager.Application.Auth;

public interface IUserRepository
{
    Task<CoachUser?> GetByEmailAsync(string email, CancellationToken cancellationToken);
    Task<CoachUser?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(CoachUser user, CancellationToken cancellationToken);
}

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string passwordHash);
}

public interface IJwtTokenService
{
    string CreateToken(CoachUser user);
}
