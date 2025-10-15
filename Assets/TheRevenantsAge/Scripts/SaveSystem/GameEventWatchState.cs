using Newtonsoft.Json;

namespace TheRevenantsAge.SaveSystem.States
{
    public class GameEventWatchState
    {
        [JsonProperty("distanceState")]
        public GameEventWatchByDistanceState GameEventWatchByDistanceState { get; set; }

        [JsonProperty("locationState")]
        public GameEventsWatchByEnterLocationState GameEventsWatchByEnterLocationState { get; set; }
    }
}