using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestManager.Domain.Entities;

namespace TestManager.Domain.Patterns.State
{
    internal class NewState: IDefectState
    {
        public DefectStatus Status => DefectStatus.New;
        public void MarkInProgress(Defect defect)
        {
            defect.SetState(new InProgressState());
        }

        public void MarkFixed(Defect defect)
        {
            throw new InvalidOperationException("Неможливо перейти з New одразу у Fixed");
        }

        public void Verify(Defect defect)
        {
            throw new InvalidOperationException("Неможливо верифікувати дефект у стані New");
        }

        public void Reopen(Defect defect)
        {
            throw new InvalidOperationException("Дефект і так у стані New");
        }
    }
}
