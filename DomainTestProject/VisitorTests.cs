using TestManager.Domain.Entities;
using TestManager.Domain.Patterns.State;
using TestManager.Domain.Patterns.Builder;
using TestManager.Domain.Patterns.Command;
using TestManager.Domain.Patterns.Visitor;

namespace DomainTestProject
{
    [TestFixture]
    public class VisitorTests
    {
        [Test]
        public void GetMatrix_UncoveredRequirement_AppearsAsGap()
        {
            var requirement = new Requirement("Login works", "desc");
            var suite = new TestSuite("Auth", "desc");

            var visitor = new TraceabilityMatrixVisitor(new List<Result>(), new List<Requirement> { requirement });
            suite.Accept(visitor);
            var matrix = visitor.GetMatrix();

            Assert.That(matrix.Any(r => r.RequirementId == requirement.GetId() && r.TestCaseId == null), Is.True);
        }
        [Test]
        public void GetMetrics_CoverageCountsRequirements_NotCases()
        {
            var covered = new Requirement("R1", "desc");
            var uncovered1 = new Requirement("R2", "desc");
            var uncovered2 = new Requirement("R3", "desc");

            var suite = new TestSuite("Suite", "desc");
            var case1 = new TestCase("C1", "steps", "expected");
            var case2 = new TestCase("C2", "steps", "expected");
            suite.AddChild(case1);
            suite.AddChild(case2);
            case1.LinkRequirement(covered);
            case2.LinkRequirement(covered);

            var visitor = new MetricsVisitor(
                new List<Result>(),
                new List<Requirement> { covered, uncovered1, uncovered2 });
            suite.Accept(visitor);

            // Два кейси перевіряють одну вимогу з трьох: покрито 1/3, а не 100%
            Assert.That(visitor.GetMetrics().CoveragePercent, Is.EqualTo(100.0 / 3).Within(0.01));
        }
    }
}
