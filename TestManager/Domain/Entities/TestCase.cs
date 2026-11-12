using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestManager.Domain.Patterns.Visitor;

namespace TestManager.Domain.Entities
{
    public class TestCase: ITestComponent
    {
        public Guid Id { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public string Steps { get; private set; } = string.Empty;
        public string ExpectedResult { get; private set; } = string.Empty;
        public Guid SuiteId { get; internal set; }
        public List<Requirement> Requirements { get; private set; } = new();

        private TestCase() { }

        public TestCase(string title, string steps, string expectedResult)
        {
            Id = Guid.NewGuid();
            Title = title;
            Steps = steps;
            ExpectedResult = expectedResult;
        }

        public string Name => Title;

        public void Accept(IVisitor visitor) => visitor.VisitCase(this);

        public void LinkRequirement(Requirement requirement) => Requirements.Add(requirement);

        public Guid GetId() => Id;
        public List<Requirement> GetRequirements() => Requirements;

        public void Update(string title, string steps, string expectedResult)
        {
            Title = title;
            Steps = steps;
            ExpectedResult = expectedResult;
        }

        public void SetRequirements(IEnumerable<Requirement> newRequirements)
        {
            Requirements.Clear();
            foreach (var requirement in newRequirements)
                Requirements.Add(requirement);
        }

    }
}
