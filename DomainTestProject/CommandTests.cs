using TestManager.Domain.Entities;
using TestManager.Domain.Patterns.State;
using TestManager.Domain.Patterns.Builder;
using TestManager.Domain.Patterns.Command;
using TestManager.Domain.Patterns.Visitor;

namespace DomainTestProject
{
    [TestFixture]
    public class CommandTests
    {
        [Test]
        public void SetResultCommand_Execute_ChangesStatus()
        {
            var testCase = new TestCase("Check login", "steps", "expected");
            var result = new Result(testCase);
            var command = new SetResultCommand(result, ResultStatus.Passed);

            command.Execute();

            Assert.That(result.GetStatus(), Is.EqualTo(ResultStatus.Passed));
        }

        [Test]
        public void SetResultCommand_Undo_RestoresPreviousStatus()
        {
            var testCase = new TestCase("Check login", "steps", "expected");
            var result = new Result(testCase);
            var command = new SetResultCommand(result, ResultStatus.Failed);
            command.Execute();

            command.Undo();

            Assert.That(result.GetStatus(), Is.EqualTo(ResultStatus.Untested));
        }
    }
}
