using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestManager.Domain.Entities;

namespace TestManager.Domain.Patterns.State
{
    internal class VerifiedState : IDefectState
    {
        public DefectStatus Status => DefectStatus.Verified;
        public void MarkInProgress(Defect defect)
        {
            throw new InvalidOperationException("Дефект уже верифіковано");
        }

        public void MarkFixed(Defect defect)
        {
            throw new InvalidOperationException("Дефект і так verified");
        }

        public void Verify(Defect defect)
        {
            throw new InvalidOperationException("Дефект і так verified");
        }

        public void Reopen(Defect defect)
        {
            defect.SetState(new InProgressState());
        }
    }
}
