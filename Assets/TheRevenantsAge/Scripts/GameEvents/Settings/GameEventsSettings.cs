using System.Collections.Generic;

namespace TheRevenantsAge.GameEvents
{
    public class GameEventsSettings
    {
        public int ShuffleDelta { get; set; }
        public Dictionary<GameEventPeriod, PeriodSettings> Periods { get; set; }
        public Dictionary<LocationType, LocationSettings> Locations { get; set; }

        public class LocationSettings
        {
            public Dictionary<int, LocationByTickSettings> Ticks { get; set; }
        }

        public class LocationByTickSettings
        {
            public float EventChance { get; set; }
        }

        public class PeriodSettings
        {
            public int Tick { get; set; }
            public float NoEventChance { get; set; }
            public float NoEventChanceDecrease { get; set; }
        }
    }
}