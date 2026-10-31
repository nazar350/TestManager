using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestManager.Domain.Patterns.Command
{
    public class CommandHistory
    {
        private readonly List<ICommand> history = new();
        private readonly object sync = new();

        public void ExecuteCommand(ICommand command)
        {
            lock (sync)
            {
                command.Execute();
                history.Add(command);
            }
        }

        public ICommand? UndoLast()
        {
            lock (sync)
            {
                if (history.Count == 0) return null;

                var last = history[^1];
                last.Undo();
                history.RemoveAt(history.Count - 1);
                return last;
            }
        }
    }
}
