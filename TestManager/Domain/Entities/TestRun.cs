using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestManager.Domain.Entities
{
    public class TestRun
    {
        private Guid Id { get; set; }
        private string Name { get; set; }
        private string BuildVersion { get; set; }
        private DateTime CreatedAt { get; set; }
        private List<Result> results = new List<Result>();


        public void AddResult (Result result)
        {
            results.Add (result);
        }
    }
}
