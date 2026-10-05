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
    }
}
