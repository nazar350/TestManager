using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestManager.Patterns.Visitor;

namespace TestManager.Domain.Entities
{
    public class TestSuite: ITestComponent
    {
        private Guid Id { get; set; }
        public string Name { get; private set; }
        private string Description { get; set; }
        private List<ITestComponent> Children = new List<ITestComponent>();

        public void AddChild (ITestComponent component)
        {
            
        }

        public void RemoveChild(ITestComponent component)
        {

        }

        public List<ITestComponent> GetChildren()
        {
            return Children;
        }

        public void Accept(IVisitor visitor)
        {
            visitor.VisitSuite(this);
            foreach (var child in Children)
            {
                child.Accept(visitor);
            }
        }
    }
}
