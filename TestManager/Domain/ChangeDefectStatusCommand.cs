namespace TestManager.Domain
{
    public class ChangeDefectStatusCommand : ICommand
    {
        private readonly Defect defect;
        private readonly Action<Defect> transition;
        private IDefectState previousState;

        public ChangeDefectStatusCommand(Defect defect, Action<Defect> transition)
        {
            this.defect = defect;
            this.transition = transition;
        }

        public void Execute()
        {
            previousState = defect.GetState();
            transition(defect);
        }

        public void Undo()
        {
            defect.SetState(previousState);
        }

        public Defect Target => defect;
    }
}
