using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestManager.Domain.Entities;

namespace TestManager.Domain.Patterns.State
{
    public interface IDefectState
    {
        DefectStatus Status { get; }
        public void MarkInProgress(Defect defect);
        public void MarkFixed(Defect defect);
        public void Verify(Defect defect);
        public void Reopen(Defect defect);
    }
}
