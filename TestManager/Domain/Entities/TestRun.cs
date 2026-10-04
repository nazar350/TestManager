using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestManager.Domain.Entities
{
    public class TestRun
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string BuildVersion { get; private set; } = string.Empty;
        public DateTime CreatedAt { get; private set; }
        public Guid? AssignedTesterId { get; private set; }
        public List<Result> Results { get; private set; } = new();

        private TestRun() { }

        public TestRun(string name, string buildVersion, Guid? assignedTesterId = null)
        {
            Id = Guid.NewGuid();
            Name = name;
            BuildVersion = buildVersion;
            CreatedAt = DateTime.UtcNow;
            AssignedTesterId = assignedTesterId;
        }

        public void AddResult(Result result)
        {
            result.TestRunId = Id;
            Results.Add(result);
        }
    }
}
