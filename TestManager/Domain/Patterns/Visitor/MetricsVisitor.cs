using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestManager.Domain.Entities;

namespace TestManager.Domain.Patterns.Visitor
{
    public class MetricsVisitor : IVisitor
    {
        private readonly List<Result> allResults;
        private readonly List<Requirement> allRequirements;
        private readonly HashSet<Guid> coveredRequirementIds = new();
        private int totalCases = 0;
        private int totalDefects = 0;

        public MetricsVisitor(List<Result> allResults, List<Requirement> allRequirements)
        {
            this.allResults = allResults;
            this.allRequirements = allRequirements;
        }

        public void VisitSuite(TestSuite suite)
        {
        }

        public void VisitCase(TestCase testCase)
        {
            totalCases++;

            foreach (var requirement in testCase.GetRequirements())
                coveredRequirementIds.Add(requirement.GetId());

            totalDefects += allResults
                .Where(r => r.GetTestCase().GetId() == testCase.GetId())
                .Sum(r => r.GetDefects().Count);
        }

        public MetricsSummary GetMetrics()
        {
            var coveredCount = allRequirements.Count(r => coveredRequirementIds.Contains(r.GetId()));

            return new MetricsSummary
            {
                CoveragePercent = allRequirements.Count == 0
                    ? 0
                    : (double)coveredCount / allRequirements.Count * 100,
                DefectDensity = totalCases == 0 ? 0 : (double)totalDefects / totalCases
            };
        }
    }
}
