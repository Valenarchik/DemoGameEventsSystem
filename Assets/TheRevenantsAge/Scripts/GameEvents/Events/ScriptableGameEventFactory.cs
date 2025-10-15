using UnityEngine;

namespace TheRevenantsAge.GameEvents
{
    public abstract class ScriptableGameEventFactory : ScriptableObject, IGameEventFactory
    {
        public abstract string Id { get; }
        public abstract int WeightChance { get; }
        public abstract IGameEvent Create();
    }
}