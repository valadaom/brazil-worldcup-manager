namespace FootballTeamManager.Application.Auth;

public sealed record CoachUser(Guid Id, string Email, string PasswordHash, string DisplayName, DateTimeOffset CreatedAt);
