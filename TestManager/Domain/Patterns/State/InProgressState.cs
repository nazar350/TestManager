using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestManager.Domain.Entities;

namespace TestManager.Domain.Patterns.State
{
    internal class InProgressState: IDefectState
    {
        public DefectStatus Status => DefectStatus.InProgress;
        public void MarkInProgress(Defect defect)
        {
            throw new InvalidOperationException("Дефект і так у стані In Progress");
        }

        public void MarkFixed(Defect defect)
        {
            defect.SetState(new FixedState());
        }

        public void Verify(Defect defect)
        {
            throw new InvalidOperationException("Неможливо верифікувати дефект, який ще не виправлено");
        }

        public void Reopen(Defect defect)
        {
            throw new InvalidOperationException("Дефект і так у роботі");
        }
    }
}
