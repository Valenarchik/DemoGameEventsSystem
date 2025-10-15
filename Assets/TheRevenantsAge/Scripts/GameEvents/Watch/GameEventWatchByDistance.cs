using System.Collections.Generic;
using System.Linq;
using TheRevenantsAge.SaveSystem.States;
using UnityEngine;

namespace TheRevenantsAge.GameEvents
{
    public interface IGameEventWatchByDistance
    {
        public void Tick(LocationType location);
        public GameEventWatchByDistanceState CreateState();
        public void Restore(GameEventWatchByDistanceState state);
        public void ChangeSettings(GameEventsSettings settings);
    }

    public class GameEventWatchByDistance : IGameEventWatchByDistance
    {
        private readonly GameEventsSettings settings;
        private readonly IGameEventsRepository eventsRepository;
        private readonly IDice dice;
        private readonly IGameEventsInvoker gameEventsInvoker;
        private readonly IRandomService random;
        private readonly ILog log;

        private Dictionary<GameEventPeriod, PeriodInformation> periodsData;
        private int tick;

        public GameEventWatchByDistance(
            GameEventsSettings settings,
            IGameEventsRepository eventsRepository,
            IDice dice,
            IGameEventsInvoker gameEventsInvoker,
            IRandomService random,
            ILog log)
        {
            this.settings = settings;
            this.eventsRepository = eventsRepository;
            this.dice = dice;
            this.gameEventsInvoker = gameEventsInvoker;
            this.random = random;
            this.log = log;

            periodsData = settings.Periods.ToDictionary(
                pair => pair.Key,
                pair =>
                {
                    var periodSettings = settings.Periods[pair.Key];

                    return new PeriodInformation()
                    {
                        RepeatNumber = 1,
                        BaseNoEventChance = periodSettings.NoEventChance,
                        NoEventChance = periodSettings.NoEventChance,
                        NoEventChanceDecrease = periodSettings.NoEventChanceDecrease
                    }.CalculateTicks(periodSettings.Tick, 1, settings.ShuffleDelta);
                });
        }

        public void Tick(LocationType location)
        {
            tick++;
            var eventsByPeriod = FindEventsBy(tick, location);
            foreach (var (periodKey, events) in eventsByPeriod)
            {
                if (events.Length == 0)
                {
                    log.Info($"{nameof(GameEventWatchByDistance)} | Skip events by period = {periodKey}");
                    continue;
                }

                var period = periodsData[periodKey];

                if (period.NoEventChance != 0 && random.Range(0f, 1f) <= period.NoEventChance)
                {
                    period.DecreaseNoEventChance();
                }
                else
                {
                    var rollEvent = dice.RollForGameEvents(events);
                    gameEventsInvoker.RiseEvent(rollEvent);
                    period.ResetNoEventChance();
                }

                period.Repeat();
                period.CalculateTicks(
                    settings.Periods[periodKey].Tick,
                    period.RepeatNumber,
                    settings.ShuffleDelta);
            }
        }

        private Dictionary<GameEventPeriod, IGameEvent[]> FindEventsBy(int tick, LocationType location)
        {
            return periodsData.Where(pair => pair.Value.NextTriggerTick == tick)
                .GroupBy(pair => pair.Key)
                .ToDictionary(
                    group => group.Key,
                    group => group
                        .SelectMany(pair => eventsRepository.GetEventsBy(location, pair.Key))
                        .ToArray()
                );
        }


        public GameEventWatchByDistanceState CreateState()
        {
            return new GameEventWatchByDistanceState()
            {
                PeriodStates = periodsData.ToDictionary(
                    pair => pair.Key,
                    pair => pair.Value.CreateState()),
                Tick = tick,
            };
        }

        public void Restore(GameEventWatchByDistanceState state)
        {
            foreach (var (key, value) in periodsData)
            {
                if (state.PeriodStates.TryGetValue(key, out var periodState))
                {
                    value.Restore(periodState);
                }
            }

            tick = state.Tick;
        }

        public void ChangeSettings(GameEventsSettings settings)

        {
            periodsData = this.settings.Periods.ToDictionary(
                pair => pair.Key,
                pair =>
                {
                    var periodSettings = settings.Periods[pair.Key];

                    return new PeriodInformation()
                    {
                        RepeatNumber = 1,
                        BaseNoEventChance = periodSettings.NoEventChance,
                        NoEventChance = periodSettings.NoEventChance,
                        NoEventChanceDecrease = periodSettings.NoEventChanceDecrease
                    }.CalculateTicks(periodSettings.Tick, 1, settings.ShuffleDelta);
                });
            tick = 0;
        }
    }

    public class PeriodInformation
    {
        public int NextTriggerTick { get; set; }

        /// <summary>
        /// Сколько раз уже сработал триггер на ивент?
        /// </summary>
        public int RepeatNumber { get; set; }

        public float BaseNoEventChance { get; set; }
        public float NoEventChance { get; set; }

        public float NoEventChanceDecrease { get; set; }


        public PeriodInformation CalculateTicks(int basePeriod, int repeatNumber, int shuffleDelta)
        {
            NextTriggerTick = basePeriod * repeatNumber + Random.Range(-shuffleDelta, shuffleDelta);
            return this;
        }

        public PeriodInformation ResetNoEventChance()
        {
            NoEventChance = BaseNoEventChance;
            return this;
        }

        public PeriodInformation DecreaseNoEventChance()
        {
            NoEventChance -= NoEventChanceDecrease;
            return this;
        }

        public PeriodInformation Repeat()
        {
            ++RepeatNumber;
            return this;
        }

        public GameEventsWatchPeriodInformationState CreateState()
        {
            return new GameEventsWatchPeriodInformationState()
            {
                Tick = NextTriggerTick,
                RepeatNumber = RepeatNumber,
                NoEventChance = NoEventChance
            };
        }

        public void Restore(GameEventsWatchPeriodInformationState state)
        {
            NextTriggerTick = state.Tick;
            RepeatNumber = state.RepeatNumber;
            NoEventChance = state.NoEventChance;
        }
    }
}