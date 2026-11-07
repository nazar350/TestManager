using System;
using System.Collections.Generic;

namespace TestManager.App.Models;

public record LinkedDefectResponse(Guid Id, string Title, string Status);

public record TraceabilityRowResponse(
    Guid RequirementId,
    string RequirementTitle,
    Guid? TestCaseId,
    string? TestCaseTitle,
    string? LastStatus,
    List<LinkedDefectResponse> Defects);

public record MetricsResponse(double CoveragePercent, double DefectDensity);