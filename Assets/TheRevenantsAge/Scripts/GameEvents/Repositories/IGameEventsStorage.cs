using System.Collections.Generic;

namespace TheRevenantsAge.GameEvents
{
    public interface IGameEventsStorage
    {
        IEnumerable<string> GetGameEventsIds();
        IGameEvent Find(string id);
    }
}