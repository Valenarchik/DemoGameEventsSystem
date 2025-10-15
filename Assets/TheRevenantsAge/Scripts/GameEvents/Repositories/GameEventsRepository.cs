using System;
using System.Collections.Generic;
using System.Linq;

namespace TheRevenantsAge.GameEvents
{
    public class GameEventsRepository : IGameEventsRepository
    {
        private readonly IGameEventsStorage eventsStorage;
        private readonly IGameEventsLocationStorage locationStorage;
        private readonly IGameEventsPeriodStorage periodStorage;

        public GameEventsRepository(
            IGameEventsStorage eventsStorage,
            IGameEventsLocationStorage locationStorage,
            IGameEventsPeriodStorage periodStorage)
        {
            this.eventsStorage = eventsStorage;
            this.locationStorage = locationStorage;
            this.periodStorage = periodStorage;
        }


        public IEnumerable<string> GetGameEventsIds()
        {
            return eventsStorage.GetGameEventsIds();
        }

        public IGameEvent Get(string id)
        {
            var gameEvent = Find(id);
            if (gameEvent == null)
            {
                throw new Exception($"Cant find game event by id = {id}");
            }

            return gameEvent;
        }

        public IGameEvent Find(string id)
        {
            return eventsStorage.Find(id);
        }

        public IEnumerable<IGameEvent> GetEventsBy(GameEventPeriod period)
        {
            return periodStorage
                .GetEventsBy(period)
                .Select(Get);
        }

        public IEnumerable<IGameEvent> GetCommonEvents()
        {
            return locationStorage
                .GetCommonEvents()
                .Select(Get);
        }

        public IEnumerable<IGameEvent> GetEventsBy(LocationType locationType)
        {
            return locationStorage
                .GetEventsBy(locationType)
                .Select(Get);
        }

        public IEnumerable<IGameEvent> GetExcludedFromCommonEventsBy(LocationType locationType)
        {
            return locationStorage
                .GetExcludedFromCommonEventsBy(locationType)
                .Select(Get);
        }

        public IEnumerable<IGameEvent> GetEventsBy(LocationType locationType, GameEventPeriod period)
        {
            return locationStorage.GetCommonEvents()
                .Except(locationStorage.GetExcludedFromCommonEventsBy(locationType))
                .Concat(locationStorage.GetEventsBy(locationType))
                .Intersect(periodStorage.GetEventsBy(period))
                .Select(Get);
        }
    }
}