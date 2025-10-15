using System.Collections.Generic;

namespace TheRevenantsAge.GameEvents
{
    public interface IGameEventsLocationStorage
    {
        IEnumerable<string> GetCommonEvents();
        IEnumerable<string> GetEventsBy(LocationType locationType);
        IEnumerable<string> GetExcludedFromCommonEventsBy(LocationType locationType);
    }
}