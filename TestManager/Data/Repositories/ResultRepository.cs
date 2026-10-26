using Microsoft.EntityFrameworkCore;
using TestManager.Domain.Entities;

namespace TestManager.Data.Repositories;

public class ResultRepository : Repository<Result>, IResultRepository
{
    public ResultRepository(TestManagerDbContext context) : base(context) { }

    public async Task<List<Result>> GetByTestRunAsync(Guid testRunId) =>
        await Context.Results
            .Include(r => r.TestCase)
            .Include(r => r.Defects)
            .Where(r => r.TestRunId == testRunId)
            .ToListAsync();

    public async Task<List<Result>> GetAllWithDetailsAsync() =>
        await Context.Results
            .Include(r => r.TestCase)
            .Include(r => r.Defects)
            .ToListAsync();
}