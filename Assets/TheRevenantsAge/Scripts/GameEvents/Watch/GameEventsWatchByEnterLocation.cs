using System;
using System.Collections.Generic;
using System.Linq;
using TheRevenantsAge.SaveSystem.States;

namespace TheRevenantsAge.GameEvents
{
    public interface IGameEventsWatchByEnterLocation
    {
        public void EnterLocationTick(LocationType location);
        public GameEventsWatchByEnterLocationState CreateState();
        public void Restore(GameEventsWatchByEnterLocationState state);
        public void ChangeSettings(GameEventsSettings settings);
    }

    public class GameEventsWatchByEnterLocation : IGameEventsWatchByEnterLocation
    {
        private readonly GameEventsSettings settings;
        private readonly IGameEventsRepository repository;
        private readonly IRandomService random;
        private readonly IDice dice;
        private readonly IGameEventsInvoker gameEventsInvoker;
        private readonly ILog log;

        private Dictionary<LocationType, LocationInformation> locationsData;

        public GameEventsWatchByEnterLocation(
            GameEventsSettings settings,
            IGameEventsRepository repository,
            IRandomService random,
            IDice dice,
            IGameEventsInvoker gameEventsInvoker,
            ILog log)
        {
            this.settings = settings;
            this.repository = repository;
            this.random = random;
            this.dice = dice;
            this.gameEventsInvoker = gameEventsInvoker;
            this.log = log;

            locationsData = settings.Locations.ToDictionary(
                pair => pair.Key,
                pair => new LocationInformation()
                {
                    CurrentTick = 0,
                });
        }

        public void EnterLocationTick(LocationType location)
        {
            if (!locationsData.ContainsKey(location))
            {
                throw new InvalidOperationException(
                    "Cant calculate event trigger! Please check your game events settings!");
            }

            var events = repository.GetEventsBy(location)
                .ToArray();
            
            if (events.Length == 0)
            {
                log.Info($"GameEventsWatchByEnterLocation | Skip event by {location}");
                return;
            }

            var locationSettings = settings.Locations[location].Ticks;
            var locationData = locationsData[location];

            locationData.Tick();
            if (locationSettings.TryGetValue(locationData.CurrentTick, out var value))
            {
                if (random.Range01() < value.EventChance)
                {
                    locationData.ResetTicks();
                    var gameEvent = dice.RollForGameEvents(events);
                    gameEventsInvoker.RiseEvent(gameEvent);
                }
            }
        }

        public GameEventsWatchByEnterLocationState CreateState()
        {
            return new GameEventsWatchByEnterLocationState()
            {
                LocationStates = locationsData.ToDictionary(
                    pair => pair.Key,
                    pair => pair.Value.CreateState())
            };
        }

        public void Restore(GameEventsWatchByEnterLocationState state)
        {
            foreach (var (key, value) in locationsData)
            {
                if (state.LocationStates.TryGetValue(key, out var periodState))
                {
                    value.Restore(periodState);
                }
            }
        }
        public void ChangeSettings(GameEventsSettings settings)

        {
            locationsData = settings.Locations.ToDictionary(
                pair => pair.Key,
                pair => new LocationInformation()
                {
                    CurrentTick = 0,
                });
        }

        public class LocationInformation
        {
            public int CurrentTick { get; set; }

            public void Tick()
            {
                CurrentTick++;
            }

            public void ResetTicks()
            {
                CurrentTick = 0;
            }

            public GameEventsWatchLocationInformationState CreateState()
            {
                return new GameEventsWatchLocationInformationState()
                {
                    Tick = CurrentTick
                };
            }

            public void Restore(GameEventsWatchLocationInformationState state)
            {
                CurrentTick = state.Tick;
            }
        }
    }
}