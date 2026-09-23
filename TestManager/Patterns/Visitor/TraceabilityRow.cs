using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestManager.Domain.Entities;

namespace TestManager.Patterns.Visitor
{
    internal class TraceabilityRow
    {
        public Guid RequirementId { get; set; }
        public string RequirementTitle { get; set; }
        public Guid? TestCaseId { get; set; }
        public string TestCaseTitle { get; set; }
        public ResultStatus? LastStatus { get; set; }
        public List<Defect> LinkedDefects { get; set; }
    }
}
