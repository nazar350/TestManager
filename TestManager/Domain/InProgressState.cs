namespace TestManager.Domain
{
    internal class InProgressState: IDefectState
    {
        public DefectStatus Status => DefectStatus.InProgress;
        public void MarkInProgress(Defect defect)
        {
            throw new InvalidOperationException("Дефект і так у стані In Progress");
        }

        public void MarkFixed(Defect defect)
        {
            defect.SetState(new FixedState());
        }

        public void Verify(Defect defect)
        {
            throw new InvalidOperationException("Неможливо верифікувати дефект, який ще не виправлено");
        }

        public void Reopen(Defect defect)
        {
            throw new InvalidOperationException("Дефект і так у роботі");
        }
    }
}
