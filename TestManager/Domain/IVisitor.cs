namespace TestManager.Domain
{
    public interface IVisitor
    {
        void VisitSuite(TestSuite suite);
        void VisitCase(TestCase testCase);
    }
}
