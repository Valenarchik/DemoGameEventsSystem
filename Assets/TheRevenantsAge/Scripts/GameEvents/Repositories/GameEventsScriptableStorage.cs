using System;
using System.Collections.Generic;
using System.Linq;
using TheRevenantsAge.GameEvents.Lazy;
using UnityEngine;

namespace TheRevenantsAge.GameEvents
{
    [CreateAssetMenu(menuName = "Events/Storages/Base")]
    public class GameEventsScriptableStorage : ScriptableObject, IGameEventsStorage
    {
        [SerializeField] private List<ScriptableGameEventFactory> gameEventFactories;

        private Dictionary<string, ScriptableGameEventFactory> gameEventsMap;
        
        private void OnEnable()
        {
            gameEventsMap = gameEventFactories
                .ToDictionary(factory => factory.Id, factory => factory);
        }

        public IEnumerable<string> GetGameEventsIds()
        {
            return gameEventsMap.Keys;
        }

        public IGameEvent Find(string id)
        {
            return gameEventsMap.TryGetValue(id, out var factory) ? new LazyEvent(factory) : null;
        }
        

#if UNITY_EDITOR
        [SerializeField] private string assetsFolder = "Assets/TheRevenantsAge/GameEvents/Events";
        
        [CustomUtilities.Attributes.EditorButton]
        public void Refresh()
        {
            gameEventFactories.Clear();
            foreach (var guid in UnityEditor.AssetDatabase.FindAssets($"t:{nameof(ScriptableGameEventFactory)}", new []{assetsFolder} ))
            {
                var path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                var asset = UnityEditor.AssetDatabase.LoadAssetAtPath<ScriptableGameEventFactory>(path);
                gameEventFactories.Add(asset);
            }    
            Debug.Log($"The storage by name {name} is refreshed");

            if (GUI.changed)
            {
                UnityEditor.EditorUtility.SetDirty(this);
            }
        }
#endif
    }
}