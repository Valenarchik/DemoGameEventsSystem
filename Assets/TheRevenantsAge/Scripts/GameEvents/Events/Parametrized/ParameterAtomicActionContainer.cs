namespace TheRevenantsAge.GameEvents
{
    public class ParameterAtomicActionContainer<TParameters, TAction>: IAtomicAction
        where TAction: IAtomicAction<TParameters>
    {
        public TParameters Parameter { get; set; }
        public TAction AtomicAction { get; set; }

        public AtomicActionInfo GetInfo()
        {
            return AtomicAction.GetInfo(Parameter);
        }

        public bool CanRise()
        {
            return AtomicAction.CanRise(Parameter);
        }

        public void Rise()
        {
            AtomicAction.Rise(Parameter);
        }
    }
}