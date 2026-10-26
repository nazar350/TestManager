using Microsoft.EntityFrameworkCore;

namespace TestManager.Data.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly TestManagerDbContext Context;

        public Repository(TestManagerDbContext context)
        {
            Context = context;
        }

        public virtual async Task<T?> GetByIdAsync(Guid id) =>
            await Context.Set<T>().FindAsync(id);

        public async Task<List<T>> GetAllAsync() =>
            await Context.Set<T>().ToListAsync();

        public async Task AddAsync(T entity) =>
            await Context.Set<T>().AddAsync(entity);

        public void Update(T entity) =>
            Context.Set<T>().Update(entity);

        public void Delete(T entity) =>
            Context.Set<T>().Remove(entity);

        public async Task SaveChangesAsync() =>
            await Context.SaveChangesAsync();
    }
}
