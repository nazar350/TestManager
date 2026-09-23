using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestManager.Domain.Entities
{
    public class Result
    {
        private Guid Id {  get; set; }
        private ResultStatus Status { get; set; }
        private string Comment { get; set; }
        private TestCase TestCase { get; set; }
        private DateTime ExecutedAt { get; set; }
        private List<Defect> defects = new List<Defect>();

        public Result(TestCase testCase)
        {
            Id = Guid.NewGuid();
            TestCase = testCase;
            defects = new List<Defect>();
        }

        public TestCase GetTestCase() => TestCase;
        public DateTime GetExecutedAt() => ExecutedAt;
        public List<Defect> GetDefects() => defects;

        public void AddDefect(Defect defect)
        {
            defects.Add(defect);
        }

        public ResultStatus GetStatus()
        {
            return Status;
        }

        public void SetStatus(ResultStatus status)
        {
            Status = status;
        }
    }
}
