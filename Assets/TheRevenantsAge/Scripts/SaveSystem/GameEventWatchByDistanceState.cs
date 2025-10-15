using System.Collections.Generic;
using Newtonsoft.Json;
using TheRevenantsAge.GameEvents;

namespace TheRevenantsAge.SaveSystem.States
{
    public class GameEventWatchByDistanceState
    {
        [JsonProperty("periodStates")]
        public Dictionary<GameEventPeriod, GameEventsWatchPeriodInformationState> PeriodStates { get; set; } = new();
        
        [JsonProperty("tick")]
        public int Tick { get; set; }
    }
}