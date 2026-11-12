namespace TestManager.Api.Dtos;

public record CreateSuiteRequest(string Name, string Description, Guid? ParentSuiteId);
public record SuiteResponse(Guid Id, string Name, string Description, Guid? ParentSuiteId);
public record TreeNodeResponse(Guid Id, string Name, string Type, List<TreeNodeResponse> Children);
public record UpdateSuiteRequest(string Name, string? Description);

public record UpdateCaseRequest(
    string Title,
    string? Steps,
    string? ExpectedResult,
    List<Guid>? RequirementIds);

public record CreateCaseRequest(
    Guid SuiteId,
    string Title,
    string Steps,
    string ExpectedResult,
    List<Guid>? RequirementIds);

public record CaseResponse(
    Guid Id,
    string Title,
    string Steps,
    string ExpectedResult,
    Guid SuiteId,
    List<RequirementResponse> Requirements);

