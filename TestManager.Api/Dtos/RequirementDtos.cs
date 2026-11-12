namespace TestManager.Api.Dtos;

public record RequirementResponse(Guid Id, string Title, string Description);
public record CreateRequirementRequest(string Title, string Description);
public record UpdateRequirementRequest(string Title, string? Description);