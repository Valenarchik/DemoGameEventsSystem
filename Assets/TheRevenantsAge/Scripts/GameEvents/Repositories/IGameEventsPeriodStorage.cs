using System.Collections.Generic;

namespace TheRevenantsAge.GameEvents
{
    public interface IGameEventsPeriodStorage
    {
        IEnumerable<string> GetEventsBy(GameEventPeriod period);
    }
}