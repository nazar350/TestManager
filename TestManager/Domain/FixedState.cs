namespace TestManager.Domain
{
    internal class FixedState : IDefectState
    {
        public DefectStatus Status => DefectStatus.Fixed;
        public void MarkInProgress(Defect defect)
        {
            throw new InvalidOperationException("Дефект уже виправлено, використай Reopen");
        }

        public void MarkFixed(Defect defect)
        {
            throw new InvalidOperationException("Дефект і так у стані Fixed");
        }

        public void Verify(Defect defect)
        {
            defect.SetState(new VerifiedState());
        }

        public void Reopen(Defect defect)
        {
            defect.SetState(new InProgressState());
        }
    }
}
