using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestManager.Domain.Patterns.Visitor;

namespace TestManager.Domain.Entities
{
    public class TestSuite: ITestComponent
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public Guid? ParentSuiteId { get; private set; }
        public List<ITestComponent> Children { get; private set; } = new();

        private TestSuite() { }

        public TestSuite(string name, string description)
        {
            Id = Guid.NewGuid();
            Name = name;
            Description = description;
        }

        public void AddChild(ITestComponent component)
        {
            if (component is TestSuite suite) suite.ParentSuiteId = Id;
            else if (component is TestCase testCase) testCase.SuiteId = Id;
            Children.Add(component);
        }

        public void RemoveChild(ITestComponent component) => Children.Remove(component);

        public List<ITestComponent> GetChildren() => Children;

        public void Accept(IVisitor visitor)
        {
            visitor.VisitSuite(this);
            foreach (var child in Children)
            {
                child.Accept(visitor);
            }
        }

        public Guid GetId() => Id;

        public void Update(string name, string description)
        {
            Name = name;
            Description = description;
        }
    }
}
