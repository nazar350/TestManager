using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestManager.Domain.Entities
{
    public class Result
    {
        public Guid Id { get; private set; }
        public ResultStatus Status { get; private set; }
        public string Comment { get; private set; } = string.Empty;
        public DateTime ExecutedAt { get; private set; }
        public Guid TestCaseId { get; private set; }
        public TestCase TestCase { get; private set; } = null!;
        public Guid TestRunId { get; internal set; }
        public List<Defect> Defects { get; private set; } = new();

        private Result() { }

        public Result(TestCase testCase)
        {
            Id = Guid.NewGuid();
            TestCase = testCase;
            TestCaseId = testCase.GetId();
            Status = ResultStatus.Untested;
            ExecutedAt = DateTime.UtcNow;
        }
        public void AddDefect(Defect defect)
        {
            defect.ResultId = Id;
            Defects.Add(defect);
        }
        public ResultStatus GetStatus() => Status;
        public void SetStatus(ResultStatus status)
        {
            Status = status;
            ExecutedAt = DateTime.UtcNow;
        }

        public void Restore(ResultStatus status, DateTime executedAt)
        {
            Status = status;
            ExecutedAt = executedAt;
        }

        public TestCase GetTestCase() => TestCase;
        public DateTime GetExecutedAt() => ExecutedAt;
        public List<Defect> GetDefects() => Defects;
    }
}
