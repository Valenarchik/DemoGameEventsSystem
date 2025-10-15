using System;
using System.Data;
using System.Linq;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace TheRevenantsAge.GameEvents
{
    [CreateAssetMenu(menuName = "Events/Settings")]
    public class GameEventsSettingsScriptableFactory : ScriptableObject
    {
        [Header("By distance watch")]
        [SerializedDictionary("Period", "Settings")]
        [SerializeField]
        private SerializedDictionary<GameEventPeriod, PeriodSettingsSerializableFactory> periodData;

        [SerializeField, Min(0)]
        private int shuffleDelta = 1;

        [Header("By enter location watch")]
        [SerializedDictionary("Location", "Settings")]
        [SerializeField]
        private SerializedDictionary<LocationType, LocationSettingSerializableFactory> locationData;

        private void Awake()
        {
            if (NotCompleteListOfGameEventPeriods())
            {
                throw new InvalidConstraintException("Not complete list of gameEvent periods");
            }

            if (NotCompleteListOfLocations())
            {
                throw new InvalidConstraintException("Not complete list of locations");
            }
        }

        private bool NotCompleteListOfGameEventPeriods()
        {
            return Enum.GetValues(typeof(GameEventPeriod))
                .OfType<GameEventPeriod>()
                .Except(periodData.Keys)
                .Any();
        }

        private bool NotCompleteListOfLocations()
        {
            return Enum.GetValues(typeof(LocationType))
                .OfType<LocationType>()
                .Except(locationData.Keys)
                .Any();
        }


        public GameEventsSettings Create()
        {
            return new GameEventsSettings
            {
                ShuffleDelta = shuffleDelta,
                Periods = periodData.ToDictionary(pair => pair.Key, pair => pair.Value.Create()),
                Locations = locationData.ToDictionary(pair => pair.Key, pair => pair.Value.Create())
            };
        }
        
        [Serializable]
        public class LocationSettingSerializableFactory
        {
            [SerializeField, SerializedDictionary("Tick", "Settings")]
            private SerializedDictionary<int, LocationByTickSettingsSerializableFactory> settings = new();
            
            public GameEventsSettings.LocationSettings Create()
            {
                return new GameEventsSettings.LocationSettings
                {
                    Ticks = settings.ToDictionary(pair => pair.Key, pair => pair.Value.Create())
                };
            }
        }

        [Serializable]
        public class LocationByTickSettingsSerializableFactory
        {
            [SerializeField, Range(0, 1)]
            private float eventChance;

            public GameEventsSettings.LocationByTickSettings Create()
            {
                return new GameEventsSettings.LocationByTickSettings
                {
                    EventChance = eventChance
                };
            }
        }

        [Serializable]
        public class PeriodSettingsSerializableFactory
        {
            [SerializeField, Min(0)]
            private int ticks;

            [SerializeField, Range(0, 1)]
            private float noEventChance;

            [SerializeField, Range(0, 1)]
            private float noEventChanceDecrease;

            public GameEventsSettings.PeriodSettings Create()
            {
                return new GameEventsSettings.PeriodSettings
                {
                    Tick = ticks,
                    NoEventChance = noEventChance,
                    NoEventChanceDecrease = noEventChanceDecrease
                };
            }
        }
    }
}