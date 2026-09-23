using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestManager.Patterns.Visitor;

namespace TestManager.Domain.Entities
{
    public class TestCase: ITestComponent
    {
        private Guid Id { get; set; }
        private string Title { get; set; }
        private string Steps { get; set; }
        private string ExpectedResult { get; set; }

        private List<Requirement> requirements = new List<Requirement>();
        
        public string Name => Title;

        public void Accept(IVisitor visitor)
        {
            visitor.VisitCase(this);
        }

        public void LinkRequirement(Requirement requirement)
        {
            requirements.Add(requirement);
        }

        public List<Requirement> GetRequirements()
        {
            return requirements;
        }

        public Guid GetId()
        {
            return Id;
        }

    }
}
