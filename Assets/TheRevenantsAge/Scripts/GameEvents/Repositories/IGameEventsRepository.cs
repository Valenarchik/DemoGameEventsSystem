using System.Collections.Generic;

namespace TheRevenantsAge.GameEvents
{
    public interface IGameEventsRepository
    {
        public IEnumerable<string> GetGameEventsIds();
        public IGameEvent Get(string id);
        public IGameEvent Find(string id);

        public IEnumerable<IGameEvent> GetEventsBy(GameEventPeriod period);

        public IEnumerable<IGameEvent> GetCommonEvents();
        public IEnumerable<IGameEvent> GetEventsBy(LocationType locationType);

        /// <summary>
        /// Возвращает все локации, которые нужно исключить из Common
        /// </summary>
        public IEnumerable<IGameEvent> GetExcludedFromCommonEventsBy(LocationType locationType);


        public IEnumerable<IGameEvent> GetEventsBy(LocationType locationType, GameEventPeriod period);
    }
}