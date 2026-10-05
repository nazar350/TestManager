using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestManager.Domain.Patterns.Visitor
{
    public class MetricsSummary
    {
        public double CoveragePercent { get; set; }
        public double DefectDensity { get; set; }
    }
}
