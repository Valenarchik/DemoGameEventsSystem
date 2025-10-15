using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace TheRevenantsAge.GameEvents
{
    [CreateAssetMenu(menuName = "Events/Storages/Location")]
    public class GameEventsLocationScriptableStorage: ScriptableObject, IGameEventsLocationStorage
    {
        [SerializeField] private string[] commonEvents;
        [SerializeField] private SerializedDictionary<LocationType, string[]> eventsByLocation;
        [SerializeField] private SerializedDictionary<LocationType, string[]> excludedFromCommonEventsByLocation;
        
        public IEnumerable<string> GetCommonEvents()
        {
            return commonEvents;
        }

        public IEnumerable<string> GetEventsBy(LocationType locationType)
        {
            if (!eventsByLocation.TryGetValue(locationType, out var value))
            {
                yield break;
            }
            
            foreach (var gameEventId in value)
            {
                yield return gameEventId;
            }
        }

        public IEnumerable<string> GetExcludedFromCommonEventsBy(LocationType locationType)
        {
            if (!excludedFromCommonEventsByLocation.TryGetValue(locationType, out var value))
            {
                yield break;
            }
            
            foreach (var gameEventId in value)
            {
                yield return gameEventId;
            }
        }
    }
}