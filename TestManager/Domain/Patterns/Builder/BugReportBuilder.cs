using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestManager.Domain.Entities;

namespace TestManager.Domain.Patterns.Builder
{
    public class BugReportBuilder : IBugReportBuilder
    {
        private string title;
        private string description;
        private Severity severity;
        private List<Attachment> attachments = new List<Attachment>();
        private Guid? reportedByUserId;

        public IBugReportBuilder SetTitle(string title)
        {
            this.title = title;
            return this;
        }

        public IBugReportBuilder SetDescription(string description)
        {
            this.description = description;
            return this;
        }

        public IBugReportBuilder SetSeverity(Severity severity)
        {
            this.severity = severity;
            return this;
        }

        public IBugReportBuilder AttachScreenshot(string path)
        {
            attachments.Add(new Attachment(AttachmentType.Screenshot, path));
            return this;
        }

        public IBugReportBuilder AttachLog(string path)
        {
            attachments.Add(new Attachment(AttachmentType.Log, path));
            return this;
        }

        public IBugReportBuilder SetCoordinates(string coordinates)
        {
            attachments.Add(new Attachment(AttachmentType.Coordinates, coordinates));
            return this;
        }

        public IBugReportBuilder SetReportedBy(Guid userId)
        {
            reportedByUserId = userId;
            return this;
        }

        public Defect GetResult()
        {
            return new Defect(title, description, severity, attachments, reportedByUserId);
        }
    }
}
