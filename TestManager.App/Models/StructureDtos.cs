using System;
using System.Collections.Generic;

namespace TestManager.App.Models;

public record SuiteResponse(Guid Id, string Name, string Description, Guid? ParentSuiteId);
public record CreateSuiteRequest(string Name, string Description, Guid? ParentSuiteId);
public record UpdateSuiteRequest(string Name, string Description);
public record CreateCaseRequest(
    Guid SuiteId,
    string Title,
    string Steps,
    string ExpectedResult,
    List<Guid> RequirementIds);

public record CaseResponse(
    Guid Id,
    string Title,
    string Steps,
    string ExpectedResult,
    Guid SuiteId,
    List<RequirementResponse> Requirements);

public record UpdateCaseRequest(
    string Title,
    string Steps,
    string ExpectedResult,
    List<Guid> RequirementIds);

public record TreeNodeResponse(Guid Id, string Name, string Type, List<TreeNodeResponse> Children)
{
    // Що показується у дереві: сьют зі стрілкою, кейс із крапкою
    public string Display => Type == "suite" ? $"▸ {Name}" : $"• {Name}";
}