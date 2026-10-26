using Microsoft.EntityFrameworkCore;
using TestManager.Domain.Entities;

namespace TestManager.Data.Repositories;

public class TestCaseRepository : Repository<TestCase>, ITestCaseRepository
{
    public TestCaseRepository(TestManagerDbContext context) : base(context) { }

    public override async Task<TestCase?> GetByIdAsync(Guid id) =>
        await Context.TestCases
            .Include(c => c.Requirements)
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<List<TestCase>> GetBySuiteAsync(Guid suiteId) =>
        await Context.TestCases
            .Include(c => c.Requirements)
            .Where(c => c.SuiteId == suiteId)
            .ToListAsync();
}