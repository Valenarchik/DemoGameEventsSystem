using Newtonsoft.Json;

namespace TheRevenantsAge.SaveSystem.States
{
    public class GameEventsWatchLocationInformationState
    {
        [JsonProperty("tick")]
        public int Tick { get; set; }
    }
}