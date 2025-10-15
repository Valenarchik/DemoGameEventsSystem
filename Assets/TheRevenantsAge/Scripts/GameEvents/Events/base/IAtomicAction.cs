namespace TheRevenantsAge.GameEvents
{
    /// <summary>
    /// Атомарное или простое действие, используется для составления более сложных действий. 
    /// </summary>
    public interface IAtomicAction
    {
        public AtomicActionInfo GetInfo();
        public bool CanRise();
        public void Rise();
    }
}