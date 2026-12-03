using TestManager.Domain;

namespace DomainTestProject
{
    [TestFixture]
    public class BuilderTests
    {
        [Test]
        public void GetResult_WithAttachments_CreatesDefectWithThem()
        {
            var defect = new BugReportBuilder()
                .SetTitle("UI overlap")
                .SetDescription("HP bar overlaps minimap")
                .SetSeverity(Severity.Medium)
                .AttachScreenshot("C:\\screens\\bug1.png")
                .AttachLog("C:\\logs\\session.log")
                .GetResult();

            Assert.That(defect.Title, Is.EqualTo("UI overlap"));
            Assert.That(defect.Attachments.Count, Is.EqualTo(2));
        }
    }
}
