using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace TheRevenantsAge.GameEvents
{
    [CreateAssetMenu(menuName = "Events/Storages/Period")]
    public class GameEventsPeriodScriptableStorage: ScriptableObject, IGameEventsPeriodStorage
    {
        [SerializeField] private SerializedDictionary<GameEventPeriod, string[]> events;
        
        public IEnumerable<string> GetEventsBy(GameEventPeriod period)
        {
            if (!events.TryGetValue(period, out var value))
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