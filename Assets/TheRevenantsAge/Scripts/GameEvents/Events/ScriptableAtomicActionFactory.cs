using UnityEngine;

namespace TheRevenantsAge.GameEvents
{
    public abstract class ScriptableAtomicActionFactory : ScriptableObject, IAtomicActionFactory
    {
        public abstract IAtomicAction Create();
    }
}