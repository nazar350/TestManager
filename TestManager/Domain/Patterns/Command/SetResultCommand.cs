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
        private DateTime previousExecutedAt;

        public SetResultCommand(Result result, ResultStatus newStatus)
        {
            this.result = result;
            this.newStatus = newStatus;
        }

        public void Execute()
        {
            previousStatus = result.GetStatus();
            previousExecutedAt = result.GetExecutedAt();
            result.SetStatus(newStatus);
        }

        public void Undo() => result.Restore(previousStatus, previousExecutedAt);
        public Result Target => result;
    }
}
