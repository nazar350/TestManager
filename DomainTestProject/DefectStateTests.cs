using TestManager.Domain.Entities;
using TestManager.Domain.Patterns.State;
using TestManager.Domain.Patterns.Builder;
using TestManager.Domain.Patterns.Command;
using TestManager.Domain.Patterns.Visitor;

namespace DomainTestProject
{
    [TestFixture]
    public class DefectStateTests
    {
        [Test]
        public void NewDefect_HasNewStatus()
        {
            var defect = new Defect("Crash on load", "desc", Severity.High, new List<Attachment>());
            Assert.That(defect.Status, Is.EqualTo(DefectStatus.New));
        }

        [Test]
        public void MarkFixed_FromNew_ThrowsException()
        {
            var defect = new Defect("Crash on load", "desc", Severity.High, new List<Attachment>());
            Assert.Throws<InvalidOperationException>(() => defect.MarkFixed());
        }

        [Test]
        public void FullLifecycle_NewToVerified_Works()
        {
            var defect = new Defect("Crash on load", "desc", Severity.High, new List<Attachment>());
            defect.MarkInProgress();
            defect.MarkFixed();
            defect.Verify();
            Assert.That(defect.Status, Is.EqualTo(DefectStatus.Verified));
        }
    }
}
