using TestManager.Domain.Entities;

namespace TestManager.Domain.Patterns.Visitor
{
    public class TraceabilityRow
    {
        public Guid RequirementId { get; set; }
        public string RequirementTitle { get; set; }
        public Guid? TestCaseId { get; set; }
        public string TestCaseTitle { get; set; }
        public ResultStatus? LastStatus { get; set; }
        public List<Defect> LinkedDefects { get; set; }
    }
}
