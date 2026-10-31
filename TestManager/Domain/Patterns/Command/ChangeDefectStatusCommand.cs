using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestManager.Domain.Entities;
using TestManager.Domain.Patterns.State;

namespace TestManager.Domain.Patterns.Command
{
    public class ChangeDefectStatusCommand : ICommand
    {
        private readonly Defect defect;
        private readonly Action<Defect> transition;
        private IDefectState previousState;

        public ChangeDefectStatusCommand(Defect defect, Action<Defect> transition)
        {
            this.defect = defect;
            this.transition = transition;
        }

        public void Execute()
        {
            previousState = defect.GetState();
            transition(defect);
        }

        public void Undo()
        {
            defect.SetState(previousState);
        }

        public Defect Target => defect;
    }
}
