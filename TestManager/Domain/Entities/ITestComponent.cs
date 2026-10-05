using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestManager.Domain.Patterns.Visitor;

namespace TestManager.Domain.Entities
{
    public interface ITestComponent
    {
        public string Name {get;}

        public void Accept(IVisitor visitor);
    }
}
