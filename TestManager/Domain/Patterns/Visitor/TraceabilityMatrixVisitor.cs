using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestManager.Domain.Entities;

namespace TestManager.Domain.Patterns.Visitor
{
    public class TraceabilityMatrixVisitor: IVisitor
    {
        private readonly List<Result> allResults;
        private readonly List<Requirement> allRequirements;
        private readonly List<TraceabilityRow> rows = new List<TraceabilityRow>();
        private readonly HashSet<Guid> coveredRequirementIds = new HashSet<Guid>();

        public TraceabilityMatrixVisitor(List<Result> allResults, List<Requirement> allRequirements)
        {
            this.allResults = allResults;
            this.allRequirements = allRequirements;
        }

        public void VisitSuite(TestSuite suite)
        {
            // сьютам самим рядок у матриці не потрібен, тільки кейсам
        }

        public void VisitCase(TestCase testCase)
        {
            var lastResult = allResults
            .Where(r => r.GetTestCase().GetId() == testCase.GetId())
            .OrderByDescending(r => r.GetExecutedAt())
            .FirstOrDefault();

            foreach (var requirement in testCase.GetRequirements())
            {
                coveredRequirementIds.Add(requirement.GetId());

                rows.Add(new TraceabilityRow
                {
                    RequirementId = requirement.GetId(),
                    RequirementTitle = requirement.GetTitle(),
                    TestCaseId = testCase.GetId(),
                    TestCaseTitle = testCase.Name,
                    LastStatus = lastResult?.GetStatus(),
                    LinkedDefects = lastResult?.GetDefects() ?? new List<Defect>()
                });
            }
        }

        public List<TraceabilityRow> GetMatrix()
        {
            foreach (var requirement in allRequirements)
            {
                if (!coveredRequirementIds.Contains(requirement.GetId()))
                {
                    rows.Add(new TraceabilityRow
                    {
                        RequirementId = requirement.GetId(),
                        RequirementTitle = requirement.GetTitle(),
                        TestCaseId = null,
                        TestCaseTitle = null,
                        LastStatus = null,
                        LinkedDefects = new List<Defect>()
                    });
                }
            }

            return rows;
        }
    }
}
