namespace TestManager.Api.Dtos;

public record CreateUserRequest(string Name, string Role);
public record UserResponse(Guid Id, string Name, string Role);
public record AssignDeveloperRequest(Guid DeveloperId);