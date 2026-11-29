using TestManager.Domain.Entities;

namespace TestManager.Domain.Patterns.Builder
{
    public interface IBugReportBuilder
    {
        IBugReportBuilder SetTitle(string title);
        IBugReportBuilder SetDescription(string description);
        IBugReportBuilder SetSeverity(Severity severity);
        IBugReportBuilder AttachScreenshot(string path);
        IBugReportBuilder AttachLog(string path);
        IBugReportBuilder SetCoordinates(string coordinates);
        IBugReportBuilder SetReportedBy(Guid userId);
        Defect GetResult();
    }
}
