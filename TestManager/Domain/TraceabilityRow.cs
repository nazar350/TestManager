namespace TestManager.Domain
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
