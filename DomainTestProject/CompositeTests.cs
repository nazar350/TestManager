using TestManager.Domain.Entities;
using TestManager.Domain.Patterns.State;
using TestManager.Domain.Patterns.Builder;
using TestManager.Domain.Patterns.Command;
using TestManager.Domain.Patterns.Visitor;

namespace DomainTestProject
{
    [TestFixture]
    public class CompositeTests
    {
        [Test]
        public void AddChild_TestCase_SetsSuiteId()
        {
            var suite = new TestSuite("Inventory", "Inventory tests");
            var testCase = new TestCase("Drag item", "1. Open inventory", "Item moves");

            suite.AddChild(testCase);

            Assert.That(testCase.SuiteId, Is.EqualTo(suite.Id));
            Assert.That(suite.GetChildren(), Contains.Item(testCase));
        }

        [Test]
        public void AddChild_NestedSuite_SetsParentSuiteId()
        {
            var parent = new TestSuite("Menu", "Menu tests");
            var child = new TestSuite("Settings submenu", "Settings");

            parent.AddChild(child);

            Assert.That(child.ParentSuiteId, Is.EqualTo(parent.Id));
        }
    }
}
