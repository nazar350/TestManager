namespace TestManager.Domain
{
    public interface ITestComponent
    {
        public string Name {get;}

        public void Accept(IVisitor visitor);
    }
}
