using Microsoft.EntityFrameworkCore;
using TestManager.Domain.Entities;

namespace TestManager.Data.Repositories;

public class DefectRepository : Repository<Defect>, IDefectRepository
{
    public DefectRepository(TestManagerDbContext context) : base(context) { }

    public override async Task<Defect?> GetByIdAsync(Guid id) =>
        await Context.Defects
            .Include(d => d.Attachments)
            .FirstOrDefaultAsync(d => d.Id == id);

    public async Task<List<Defect>> GetByResultAsync(Guid resultId) =>
        await Context.Defects
            .Include(d => d.Attachments)
            .Where(d => d.ResultId == resultId)
            .ToListAsync();
}