using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestManager.Domain.Entities;

namespace TestManager.Domain.Patterns.Command
{
    public class SetResultCommand : ICommand
    {
        private readonly Result result;
        private readonly ResultStatus newStatus;
        private ResultStatus previousStatus;

        public SetResultCommand(Result result, ResultStatus newStatus)
        {
            this.result = result;
            this.newStatus = newStatus;
        }

        public void Execute()
        {
            previousStatus = result.GetStatus();
            result.SetStatus(newStatus);
        }

        public void Undo()
        {
            result.SetStatus(previousStatus);
        }
    }
}
