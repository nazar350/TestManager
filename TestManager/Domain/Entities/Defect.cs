using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestManager.Patterns.State;

namespace TestManager.Domain.Entities
{
    public class Defect
    {
        private Guid Id { get; set; }
        private string Title { get; set; }
        private string Description { get; set; }
        private Severity Severity { get; set; }
        private List<Attachment> Attachments = new List<Attachment>();
        private IDefectState currentState { get; set; }

        public Defect(string title, string description, Severity severity, List<Attachment> attachments)
        {
            Title = title;
            Description = description;
            Severity = severity;
            Attachments = attachments;
            currentState = new NewState();
        }

        public IDefectState GetState()
        {
            return currentState;
        }

        public void SetState(IDefectState state)
        {
            currentState = state;
        }

        public void MarkInProgress()
        {
            currentState.MarkInProgress(this);
        }

        public void MarkFixed()
        {

        }

        public void Verify()
        {

        }

        public void Reopen()
        {

        }
    }
}
