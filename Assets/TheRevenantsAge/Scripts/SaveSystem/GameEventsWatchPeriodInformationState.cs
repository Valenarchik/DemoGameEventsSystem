using Newtonsoft.Json;

namespace TheRevenantsAge.SaveSystem.States
{
    public class GameEventsWatchPeriodInformationState
    {
        [JsonProperty("tick")]
        public int Tick { get; set; }

        [JsonProperty("repeatNumber")]
        public int RepeatNumber { get; set; }

        [JsonProperty("noEventChance")]
        public float NoEventChance { get; set; }
    }
}