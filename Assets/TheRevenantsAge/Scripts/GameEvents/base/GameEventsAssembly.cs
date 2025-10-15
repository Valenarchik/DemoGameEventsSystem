using UnityEngine;
using UnityEngine.Serialization;

namespace TheRevenantsAge.GameEvents
{
    [CreateAssetMenu(menuName = "Events/AssemblyData", fileName = "AssemblyData")]
    public class GameEventsAssembly: ScriptableObject
    {
        [Header("Storages")]
        [SerializeField] private GameEventsScriptableStorage gameEventsScriptableStorage;
        [SerializeField] private GameEventsPeriodScriptableStorage gameEventsPeriodScriptableStorage;
        [SerializeField] private GameEventsLocationScriptableStorage gameEventsLocationScriptableStorage;
        
        [Header("Settings")]
        [SerializeField] private GameEventsSettingsScriptableFactory gameEventsSettingsScriptableFactory;

        public GameEventsScriptableStorage GameEventsScriptableStorage => gameEventsScriptableStorage;
        public GameEventsPeriodScriptableStorage GameEventsPeriodScriptableStorage => gameEventsPeriodScriptableStorage;
        public GameEventsLocationScriptableStorage GameEventsLocationScriptableStorage => gameEventsLocationScriptableStorage;
        public GameEventsSettingsScriptableFactory GameEventsSettingsScriptableFactory => gameEventsSettingsScriptableFactory;
    }
}