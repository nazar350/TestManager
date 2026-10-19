using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestManager.Domain.Entities;

namespace TestManager.Data.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(Guid id);
        Task<List<T>> GetAllAsync();
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
        Task SaveChangesAsync();
    }

    public interface ITestSuiteRepository : IRepository<TestSuite>
    {
        Task<ITestComponent> GetTreeAsync(Guid rootSuiteId);
    }

    public interface ITestCaseRepository : IRepository<TestCase>
    {
        Task<List<TestCase>> GetBySuiteAsync(Guid suiteId);
    }

    public interface IResultRepository : IRepository<Result>
    {
        Task<List<Result>> GetByTestRunAsync(Guid testRunId);
        Task<List<Result>> GetAllWithDetailsAsync();
    }

    public interface IDefectRepository : IRepository<Defect>
    {
        Task<List<Defect>> GetByResultAsync(Guid resultId);
    }

    public interface ITestRunRepository : IRepository<TestRun> { }
    public interface IRequirementRepository : IRepository<Requirement> { }
    public interface IUserRepository : IRepository<User> { }
}
