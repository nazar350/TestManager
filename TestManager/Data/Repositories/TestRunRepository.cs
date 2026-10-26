using TestManager.Domain.Entities;

namespace TestManager.Data.Repositories;

public class TestRunRepository : Repository<TestRun>, ITestRunRepository
{
    public TestRunRepository(TestManagerDbContext context) : base(context) { }
}