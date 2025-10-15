using System.Collections.Generic;
using Newtonsoft.Json;

namespace TheRevenantsAge.SaveSystem.States
{
    public class GameEventsWatchByEnterLocationState
    {
        [JsonProperty("locationStates")]
        public Dictionary<LocationType, GameEventsWatchLocationInformationState> LocationStates { get; set; } = new();
    }
}