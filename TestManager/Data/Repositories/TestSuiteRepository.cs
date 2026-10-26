using Microsoft.EntityFrameworkCore;
using TestManager.Domain.Entities;

namespace TestManager.Data.Repositories;

public class TestSuiteRepository : Repository<TestSuite>, ITestSuiteRepository
{
    public TestSuiteRepository(TestManagerDbContext context) : base(context) { }

    public async Task<ITestComponent> GetTreeAsync(Guid rootSuiteId)
    {
        var allSuites = await Context.TestSuites.AsNoTracking().ToListAsync();
        var allCases = await Context.TestCases.AsNoTracking()
            .Include(c => c.Requirements)
            .ToListAsync();

        return BuildNode(rootSuiteId, allSuites, allCases);
    }

    private TestSuite BuildNode(Guid suiteId, List<TestSuite> suites, List<TestCase> cases)
    {
        var suite = suites.FirstOrDefault(s => s.Id == suiteId)
            ?? throw new KeyNotFoundException($"Test suite {suiteId} not found");

        foreach (var child in suites.Where(s => s.ParentSuiteId == suiteId))
            suite.AddChild(BuildNode(child.Id, suites, cases));

        foreach (var testCase in cases.Where(c => c.SuiteId == suiteId))
            suite.AddChild(testCase);

        return suite;
    }
}