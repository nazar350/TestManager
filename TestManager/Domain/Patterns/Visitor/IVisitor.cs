using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestManager.Domain.Entities;

namespace TestManager.Domain.Patterns.Visitor
{
    public interface IVisitor
    {
        void VisitSuite(TestSuite suite);
        void VisitCase(TestCase testCase);
    }
}
