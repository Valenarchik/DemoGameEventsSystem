namespace TheRevenantsAge.GameEvents
{
    public interface IAtomicAction<in TParameter>
    {
        public AtomicActionInfo GetInfo(TParameter parameters);
        public bool CanRise(TParameter parameters);
        public void Rise(TParameter parameters);
    }
}