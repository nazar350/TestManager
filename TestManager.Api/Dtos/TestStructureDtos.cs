namespace TestManager.Api.Dtos;

public record CreateSuiteRequest(string Name, string Description, Guid? ParentSuiteId);
public record SuiteResponse(Guid Id, string Name, string Description, Guid? ParentSuiteId);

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

public record TreeNodeResponse(Guid Id, string Name, string Type, List<TreeNodeResponse> Children);