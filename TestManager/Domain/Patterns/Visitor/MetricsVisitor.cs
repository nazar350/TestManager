using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestManager.Domain.Entities;

namespace TestManager.Domain.Patterns.Visitor
{
    internal class MetricsVisitor : IVisitor
    {
        private readonly List<Result> allResults;
        private int totalCases = 0;
        private int coveredCases = 0;
        private int totalDefects = 0;

        public MetricsVisitor(List<Result> allResults)
        {
            this.allResults = allResults;
        }

        public void VisitSuite(TestSuite suite)
        {

        }

        public void VisitCase(TestCase testCase)
        {
            totalCases++;

            if (testCase.GetRequirements().Count > 0)
            {
                coveredCases++;
            }

            totalDefects += allResults
                .Where(r => r.GetTestCase().GetId() == testCase.GetId())
                .Sum(r => r.GetDefects().Count);
        }

        public MetricsSummary GetMetrics()
        {
            return new MetricsSummary
            {
                CoveragePercent = totalCases == 0 ? 0 : (double)coveredCases / totalCases * 100,
                DefectDensity = totalCases == 0 ? 0 : (double)totalDefects / totalCases
            };
        }
    }
}
