using System;
using System.Collections.Generic;

namespace TestManager.App.Models;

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

public record SetResultStatusRequest(string Status);
public record UndoResponse(string Undone);