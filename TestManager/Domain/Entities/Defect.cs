using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestManager.Domain.Patterns.State;

namespace TestManager.Domain.Entities
{
    public class Defect
    {
        public Guid Id { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public Severity Severity { get; private set; }
        public DefectStatus Status { get; private set; }
        public Guid ResultId { get; internal set; }
        public Guid? ReportedByUserId { get; private set; }
        public Guid? AssignedDeveloperId { get; private set; }
        public List<Attachment> Attachments { get; private set; } = new();

        private Defect() { }

        public Defect(string title, string description, Severity severity,
            List<Attachment> attachments, Guid? reportedByUserId = null)
        {
            Id = Guid.NewGuid();
            Title = title;
            Description = description;
            Severity = severity;
            Attachments = attachments;
            Status = DefectStatus.New;
            ReportedByUserId = reportedByUserId;
        }

        public void AssignDeveloper(Guid developerId) => AssignedDeveloperId = developerId;

        private IDefectState CurrentState => Status switch
        {
            DefectStatus.New => new NewState(),
            DefectStatus.InProgress => new InProgressState(),
            DefectStatus.Fixed => new FixedState(),
            DefectStatus.Verified => new VerifiedState(),
            _ => throw new InvalidOperationException()
        };

        public IDefectState GetState() => CurrentState;
        public void SetState(IDefectState state) => Status = state.Status;

        public void MarkInProgress() => CurrentState.MarkInProgress(this);
        public void MarkFixed() => CurrentState.MarkFixed(this);
        public void Verify() => CurrentState.Verify(this);
        public void Reopen() => CurrentState.Reopen(this);
    }
}
