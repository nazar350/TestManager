using TestManager.Domain.Entities;

namespace TestManager.Data.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(TestManagerDbContext context) : base(context) { }
}