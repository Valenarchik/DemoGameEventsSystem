using UnityEngine;

namespace TheRevenantsAge.GameEvents.AtomicActions
{
    public abstract class AtomicActionFactory : ScriptableObject, IAtomicActionFactory
    {
        public abstract IAtomicAction Create();
    }
}