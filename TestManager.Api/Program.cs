using Microsoft.EntityFrameworkCore;
using TestManager.Api.Endpoints;
using TestManager.Data;
using TestManager.Data.Repositories;
using TestManager.Domain.Patterns.Command;

var builder = WebApplication.CreateBuilder(args);

var connectionString = Environment.GetEnvironmentVariable("TESTMANAGER_DB")
    ?? throw new InvalidOperationException("«м≥нна середовища TESTMANAGER_DB не задана");

builder.Services.AddDbContext<TestManagerDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddScoped<IRequirementRepository, RequirementRepository>();
builder.Services.AddScoped<ITestSuiteRepository, TestSuiteRepository>();
builder.Services.AddScoped<ITestCaseRepository, TestCaseRepository>();
builder.Services.AddScoped<ITestRunRepository, TestRunRepository>();
builder.Services.AddScoped<IResultRepository, ResultRepository>();
builder.Services.AddScoped<IDefectRepository, DefectRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddSingleton<CommandHistory>();

var app = builder.Build();

app.MapRequirementEndpoints();
app.MapResultEndpoints();
app.MapReportEndpoints();
app.MapDefectEndpoints();
app.MapSuiteEndpoints();
app.MapCaseEndpoints();
app.MapUserEndpoints();
app.MapRunEndpoints();


app.Run();