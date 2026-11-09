using System;
using System.Collections.Generic;

namespace TestManager.App.Models;

public record CreateDefectRequest(
    string Title,
    string? Description,
    string Severity,
    List<string>? ScreenshotPaths,
    List<string>? LogPaths,
    string? Coordinates,
    Guid? ReportedByUserId);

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

public record DefectSummaryResponse(
    Guid Id,
    string Title,
    string Severity,
    string Status,
    Guid ResultId,
    Guid? AssignedDeveloperId);

public record SetDefectStatusRequest(string Action);
public record AssignDeveloperRequest(Guid DeveloperId);
public record UserResponse(Guid Id, string Name, string Role);
public record AttachmentResponse(Guid Id, string Type, string Data);
public record CreateUserRequest(string Name, string Role);