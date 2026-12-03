namespace TestManager.Domain
{
    public interface IDefectState
    {
        DefectStatus Status { get; }
        public void MarkInProgress(Defect defect);
        public void MarkFixed(Defect defect);
        public void Verify(Defect defect);
        public void Reopen(Defect defect);
    }
}
