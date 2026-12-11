using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using TestManager.Data;
using TestManager.Data.Repositories;
using TestManager.Domain;
// + using на namespace-и сутностей, BugReportBuilder і TraceabilityMatrixVisitor

namespace DomainTestProject;

[TestFixture]
public class DataLayerTests
{
    private static readonly string ConnectionString =
        Environment.GetEnvironmentVariable("TestManager")
        ?? "Server=localhost;Database=qa_test_manager;User=root;Password=;";

    private TestManagerDbContext _context = null!;
    private IDbContextTransaction _transaction = null!;

    private RequirementRepository _requirements = null!;
    private TestSuiteRepository _suites = null!;
    private TestCaseRepository _cases = null!;
    private TestRunRepository _runs = null!;
    private ResultRepository _results = null!;
    private DefectRepository _defects = null!;

    [SetUp]
    public async Task SetUp()
    {
        var options = new DbContextOptionsBuilder<TestManagerDbContext>()
            .UseMySql(ConnectionString, ServerVersion.AutoDetect(ConnectionString))
            .Options;

        _context = new TestManagerDbContext(options);
        _transaction = await _context.Database.BeginTransactionAsync();

        _requirements = new RequirementRepository(_context);
        _suites = new TestSuiteRepository(_context);
        _cases = new TestCaseRepository(_context);
        _runs = new TestRunRepository(_context);
        _results = new ResultRepository(_context);
        _defects = new DefectRepository(_context);
    }

    [TearDown]
    public async Task TearDown()
    {
        await _transaction.RollbackAsync();
        await _transaction.DisposeAsync();
        await _context.DisposeAsync();
    }

    private async Task<(TestRun run, Result result, TestCase testCase)> CreateRunWithResultAsync()
    {
        var suite = new TestSuite("Suite", "desc");
        var testCase = new TestCase("Case", "steps", "expected");
        suite.AddChild(testCase);

        var run = new TestRun("Run 1", "1.0.0");
        var result = new Result(testCase);
        run.AddResult(result);

        await _suites.AddAsync(suite);
        await _cases.AddAsync(testCase);
        await _runs.AddAsync(run);
        await _runs.SaveChangesAsync();

        return (run, result, testCase);
    }

    [Test]
    public async Task Database_IsReachable()
    {
        Assert.That(await _context.Database.CanConnectAsync(), Is.True);
    }

    [Test]
    public async Task Requirement_SavedAndReadBack()
    {
        var requirement = new Requirement("Inventory works", "Player can move items");
        await _requirements.AddAsync(requirement);
        await _requirements.SaveChangesAsync();
        _context.ChangeTracker.Clear();   // інакше читання піде з пам'яті, а не з бази

        var loaded = await _requirements.GetByIdAsync(requirement.Id);

        Assert.That(loaded, Is.Not.Null);
        Assert.That(loaded!.Title, Is.EqualTo("Inventory works"));
    }

    [Test]
    public async Task TestCase_LinkedRequirement_IsLoadedBack()
    {
        var suite = new TestSuite("Inventory", "desc");
        var requirement = new Requirement("Drag item", "desc");
        var testCase = new TestCase("Drag potion", "1. Open inventory", "Potion in slot");
        suite.AddChild(testCase);
        testCase.LinkRequirement(requirement);

        await _suites.AddAsync(suite);
        await _requirements.AddAsync(requirement);
        await _cases.AddAsync(testCase);
        await _suites.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        var loaded = await _cases.GetByIdAsync(testCase.Id);

        Assert.That(loaded, Is.Not.Null);
        Assert.That(loaded!.Requirements.Count, Is.EqualTo(1));
        Assert.That(loaded.Requirements[0].Id, Is.EqualTo(requirement.Id));
        Assert.That(loaded.SuiteId, Is.EqualTo(suite.Id));
    }

    [Test]
    public async Task GetTree_RebuildsCompositeFromTables()
    {
        var root = new TestSuite("Root", "root");
        var child = new TestSuite("Child", "child");
        var rootCase = new TestCase("Root case", "steps", "expected");
        var childCase = new TestCase("Child case", "steps", "expected");

        root.AddChild(child);
        root.AddChild(rootCase);
        child.AddChild(childCase);

        await _suites.AddAsync(root);
        await _suites.AddAsync(child);
        await _cases.AddAsync(rootCase);
        await _cases.AddAsync(childCase);
        await _suites.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        var tree = (TestSuite)await _suites.GetTreeAsync(root.Id);

        Assert.That(tree.GetChildren().Count, Is.EqualTo(2));

        var loadedChild = tree.GetChildren().OfType<TestSuite>().Single();
        Assert.That(loadedChild.Name, Is.EqualTo("Child"));
        Assert.That(loadedChild.GetChildren().OfType<TestCase>().Single().Name,
            Is.EqualTo("Child case"));
    }

    [Test]
    public async Task Defect_WithAttachments_PersistsAndKeepsState()
    {
        var (_, result, _) = await CreateRunWithResultAsync();

        var defect = new BugReportBuilder()
            .SetTitle("Crash on load")
            .SetDescription("Game crashes after loading screen")
            .SetSeverity(Severity.High)
            .AttachScreenshot("C:\\shots\\1.png")
            .AttachLog("C:\\logs\\1.log")
            .SetCoordinates("x=10;y=20;z=5")
            .GetResult();
        result.AddDefect(defect);
        result.SetStatus(ResultStatus.Failed);

        await _results.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        var loaded = (await _defects.GetByResultAsync(result.Id)).Single();
        Assert.That(loaded.Attachments.Count, Is.EqualTo(3));
        Assert.That(loaded.Status, Is.EqualTo(DefectStatus.New));

        loaded.MarkInProgress();
        await _defects.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        var reloaded = await _defects.GetByIdAsync(defect.Id);
        Assert.That(reloaded, Is.Not.Null);
        Assert.That(reloaded!.Status, Is.EqualTo(DefectStatus.InProgress));
        Assert.That(reloaded.Attachments.Count, Is.EqualTo(3));
    }

    [Test]
    public async Task ResultRepository_LoadsTestCaseAndDefects()
    {
        var (run, result, _) = await CreateRunWithResultAsync();
        result.AddDefect(new Defect("Bug", "desc", Severity.Low, new List<Attachment>()));
        await _results.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        var byRun = (await _results.GetByTestRunAsync(run.Id)).Single();
        Assert.That(byRun.TestCase, Is.Not.Null);
        Assert.That(byRun.Defects.Count, Is.EqualTo(1));

        var all = await _results.GetAllWithDetailsAsync();
        Assert.That(all.Any(r => r.Id == result.Id && r.TestCase != null), Is.True);
    }

    [Test]
    public async Task TraceabilityMatrix_BuiltFromDatabaseData()
    {
        var covered = new Requirement("Covered", "has a test");
        var uncovered = new Requirement("Uncovered", "no test");

        var suite = new TestSuite("Suite", "desc");
        var testCase = new TestCase("Case", "steps", "expected");
        suite.AddChild(testCase);
        testCase.LinkRequirement(covered);

        var run = new TestRun("Run", "1.0");
        var result = new Result(testCase);
        run.AddResult(result);
        result.SetStatus(ResultStatus.Failed);
        result.AddDefect(new Defect("Bug", "desc", Severity.High, new List<Attachment>()));

        await _requirements.AddAsync(covered);
        await _requirements.AddAsync(uncovered);
        await _suites.AddAsync(suite);
        await _cases.AddAsync(testCase);
        await _runs.AddAsync(run);
        await _runs.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        var tree = await _suites.GetTreeAsync(suite.Id);
        var allResults = await _results.GetAllWithDetailsAsync();
        var allRequirements = await _requirements.GetAllAsync();

        var visitor = new TraceabilityMatrixVisitor(allResults, allRequirements);
        tree.Accept(visitor);
        var matrix = visitor.GetMatrix();

        var coveredRow = matrix.Single(r => r.RequirementId == covered.Id);
        Assert.That(coveredRow.TestCaseId, Is.EqualTo(testCase.Id));
        Assert.That(coveredRow.LastStatus, Is.EqualTo(ResultStatus.Failed));
        Assert.That(coveredRow.LinkedDefects.Count, Is.EqualTo(1));

        var gapRow = matrix.Single(r => r.RequirementId == uncovered.Id);
        Assert.That(gapRow.TestCaseId, Is.Null);
    }

    [Test]
    public async Task GetTree_And_SetResult_Are_Fast()
    {
        var root = new TestSuite("Root", "root");
        await _suites.AddAsync(root);

        var run = new TestRun("Perf run", "1.0.0");
        for (int s = 0; s < 5; s++)
        {
            var child = new TestSuite($"Suite {s}", "desc");
            root.AddChild(child);
            await _suites.AddAsync(child);

            for (int c = 0; c < 10; c++)
            {
                var testCase = new TestCase($"Case {s}-{c}", "steps", "expected");
                child.AddChild(testCase);
                await _cases.AddAsync(testCase);
                run.AddResult(new Result(testCase));
            }
        }
        await _runs.AddAsync(run);
        await _runs.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        var sw = System.Diagnostics.Stopwatch.StartNew();
        var tree = (TestSuite)await _suites.GetTreeAsync(root.Id);
        sw.Stop();
        var treeMs = sw.ElapsedMilliseconds;
        TestContext.WriteLine($"GetTreeAsync (50 кейсів): {treeMs} ms");

        Assert.That(tree.GetChildren().Count, Is.EqualTo(5));
        Assert.That(treeMs, Is.LessThan(1000));

        var results = await _results.GetByTestRunAsync(run.Id);
        var first = results.First();

        sw.Restart();
        first.SetStatus(ResultStatus.Passed);
        await _results.SaveChangesAsync();
        sw.Stop();
        var setMs = sw.ElapsedMilliseconds;
        TestContext.WriteLine($"SetResult + збереження: {setMs} ms");

        Assert.That(setMs, Is.LessThan(1000));
    }

}