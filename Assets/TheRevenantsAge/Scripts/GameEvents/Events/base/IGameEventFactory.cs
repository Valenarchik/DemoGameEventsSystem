namespace TheRevenantsAge.GameEvents
{
    public interface IGameEventFactory
    {
        public string Id { get; }
        public int WeightChance { get; }
        public IGameEvent Create();
    }
}