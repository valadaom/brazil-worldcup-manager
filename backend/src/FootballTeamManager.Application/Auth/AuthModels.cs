namespace FootballTeamManager.Application.Auth;

public sealed record RegisterUserRequest(string Email, string Password, string DisplayName);

public sealed record LoginRequest(string Email, string Password);

public sealed record AuthResponse(Guid Id, string Email, string DisplayName, string Token);

public sealed record UserResponse(Guid Id, string Email, string DisplayName);
