using System.Collections.Generic;
using TheRevenantsAge.GameEvents;

namespace TheRevenantsAge.Tests.GameEvents
{
    public class MockStorage : IGameEventsStorage, IGameEventsLocationStorage, IGameEventsPeriodStorage
    {
        private readonly Dictionary<string, IGameEvent> main;
        private readonly string[] common;
        private readonly Dictionary<LocationType, string[]> location;
        private readonly Dictionary<LocationType, string[]> exclusiveLocation;
        private readonly Dictionary<GameEventPeriod, string[]> period;

        public MockStorage(
            Dictionary<string, IGameEvent> main,
            string[] common,
            Dictionary<LocationType, string[]> location,
            Dictionary<LocationType, string[]> exclusiveLocation,
            Dictionary<GameEventPeriod, string[]> period)
        {
            this.main = main;
            this.common = common;
            this.location = location;
            this.exclusiveLocation = exclusiveLocation;
            this.period = period;
        }

        public IEnumerable<string> GetGameEventsIds()
        {
            return main.Keys;
        }

        public IGameEvent Find(string id)
        {
            return main.TryGetValue(id, out var value) ? value : null;
        }

        public IEnumerable<string> GetCommonEvents()
        {
            return common;
        }

        public IEnumerable<string> GetEventsBy(LocationType locationType)
        {
            return location[locationType];
        }

        public IEnumerable<string> GetExcludedFromCommonEventsBy(LocationType locationType)
        {
            return exclusiveLocation[locationType];
        }

        public IEnumerable<string> GetEventsBy(GameEventPeriod period)
        {
            return this.period[period];
        }

        public static MockStorage BigStorage => new MockStorage(
            new Dictionary<string, IGameEvent>()
            {
                ["common1"] = new MockEvent()
                {
                    Title = "common1"
                },
                ["common2"] = new MockEvent()
                {
                    Title = "common2"
                },
                ["common3"] = new MockEvent()
                {
                    Title = "common3"
                },
                ["forest1"] = new MockEvent()
                {
                    Title = "forest1"
                },
                ["forest2"] = new MockEvent()
                {
                    Title = "2"
                }
            },
            new[] {"common1", "common2", "common3"},
            new Dictionary<LocationType, string[]>()
            {
                [LocationType.Forest] = new[] {"forest1", "forest2"}
            },
            new Dictionary<LocationType, string[]>()
            {
                [LocationType.Forest] = new[] {"common1"}
            },
            new Dictionary<GameEventPeriod, string[]>()
            {
                [GameEventPeriod.Low] = new[] {"common1", "common2", "forest1", "forest2"}
            }
        );
    }
}