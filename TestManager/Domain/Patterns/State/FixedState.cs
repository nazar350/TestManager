using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestManager.Domain.Entities;

namespace TestManager.Domain.Patterns.State
{
    internal class FixedState : IDefectState
    {
        public DefectStatus Status => DefectStatus.Fixed;
        public void MarkInProgress(Defect defect)
        {
            throw new InvalidOperationException("Дефект уже виправлено, використай Reopen");
        }

        public void MarkFixed(Defect defect)
        {
            throw new InvalidOperationException("Дефект і так у стані Fixed");
        }

        public void Verify(Defect defect)
        {
            defect.SetState(new VerifiedState());
        }

        public void Reopen(Defect defect)
        {
            defect.SetState(new InProgressState());
        }
    }
}
