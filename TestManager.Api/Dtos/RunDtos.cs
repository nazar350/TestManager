namespace TestManager.Api.Dtos;

public record CreateRunRequest(
    string Name,
    string BuildVersion,
    Guid? AssignedTesterId,
    List<Guid> CaseIds);

public record RunResponse(
    Guid Id,
    string Name,
    string BuildVersion,
    DateTime CreatedAt,
    Guid? AssignedTesterId);

public record ResultResponse(
    Guid Id,
    Guid TestCaseId,
    string CaseTitle,
    string Status,
    string Comment,
    DateTime ExecutedAt,
    int DefectsCount);