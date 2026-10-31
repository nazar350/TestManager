namespace TestManager.Api.Dtos;

public record CreateDefectRequest(
    string Title,
    string? Description,
    string Severity,
    List<string>? ScreenshotPaths,
    List<string>? LogPaths,
    string? Coordinates,
    Guid? ReportedByUserId);

public record AttachmentResponse(Guid Id, string Type, string Data);

public record DefectResponse(
    Guid Id,
    string Title,
    string Description,
    string Severity,
    string Status,
    Guid ResultId,
    Guid? ReportedByUserId,
    Guid? AssignedDeveloperId,
    List<AttachmentResponse> Attachments);

public record SetDefectStatusRequest(string Action);

public record DefectSummaryResponse(
    Guid Id,
    string Title,
    string Severity,
    string Status,
    Guid ResultId,
    Guid? AssignedDeveloperId);