using Microsoft.EntityFrameworkCore;
using TestManager.Domain.Entities;

namespace TestManager.Data
{
    public class TestManagerDbContext : DbContext
    {
        public TestManagerDbContext(DbContextOptions<TestManagerDbContext> options)
            : base(options) { }
        public DbSet<Requirement> Requirements => Set<Requirement>();
        public DbSet<TestSuite> TestSuites => Set<TestSuite>();
        public DbSet<TestCase> TestCases => Set<TestCase>();
        public DbSet<TestRun> TestRuns => Set<TestRun>();
        public DbSet<Result> Results => Set<Result>();
        public DbSet<Defect> Defects => Set<Defect>();
        public DbSet<Attachment> Attachments => Set<Attachment>();
        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Requirement>().Property(x => x.Id).ValueGeneratedNever();
            modelBuilder.Entity<TestSuite>().Property(x => x.Id).ValueGeneratedNever();
            modelBuilder.Entity<TestCase>().Property(x => x.Id).ValueGeneratedNever();
            modelBuilder.Entity<TestRun>().Property(x => x.Id).ValueGeneratedNever();
            modelBuilder.Entity<Result>().Property(x => x.Id).ValueGeneratedNever();
            modelBuilder.Entity<Defect>().Property(x => x.Id).ValueGeneratedNever();
            modelBuilder.Entity<Attachment>().Property(x => x.Id).ValueGeneratedNever();
            modelBuilder.Entity<User>().Property(x => x.Id).ValueGeneratedNever();

            modelBuilder.Entity<TestSuite>(e =>
            {
                e.Ignore(s => s.Children);
                e.HasOne<TestSuite>().WithMany()
                    .HasForeignKey(s => s.ParentSuiteId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<TestCase>(e =>
            {
                e.HasOne<TestSuite>().WithMany()
                    .HasForeignKey(c => c.SuiteId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasMany(c => c.Requirements).WithMany().UsingEntity<Dictionary<string, object>>(
                    "TestCaseRequirements",
                    j => j.HasOne<Requirement>().WithMany().HasForeignKey("RequirementId"),
                    j => j.HasOne<TestCase>().WithMany().HasForeignKey("TestCaseId"));
            });

            modelBuilder.Entity<TestRun>(e =>
            {
                e.HasMany(r => r.Results).WithOne()
                    .HasForeignKey(r => r.TestRunId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne<User>().WithMany()
                    .HasForeignKey(r => r.AssignedTesterId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Result>(e =>
            {
                e.HasOne(r => r.TestCase).WithMany()
                    .HasForeignKey(r => r.TestCaseId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasMany(r => r.Defects).WithOne()
                    .HasForeignKey(d => d.ResultId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Defect>(e =>
            {
                e.HasMany(d => d.Attachments).WithOne()
                    .HasForeignKey(a => a.DefectId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne<User>().WithMany()
                    .HasForeignKey(d => d.ReportedByUserId)
                    .OnDelete(DeleteBehavior.SetNull);

                e.HasOne<User>().WithMany()
                    .HasForeignKey(d => d.AssignedDeveloperId)
                    .OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}

