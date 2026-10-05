using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestManager.Domain.Patterns.Command
{
    public class CommandHistory
    {
        private readonly List<ICommand> history = new List<ICommand>();

        public void ExecuteCommand(ICommand command)
        {
            command.Execute();
            history.Add(command);
        }

        public void UndoLast()
        {
            if (history.Count == 0) return;

            var last = history[^1];
            last.Undo();
            history.RemoveAt(history.Count - 1);
        }
    }
}
