using TheRevenantsAge.SaveSystem.States;

namespace TheRevenantsAge.GameEvents
{
    /// <summary>
    /// Часы. Каждый игровой ход должен вызываться метод Tick. После некоторого количества тиков сработает ивент.
    /// </summary>
    public interface IGameEventsWatch
    {
        public void Tick(LocationType location);
        public void EnterLocationTick(LocationType location);

        /// <summary>
        /// Возращает данные для сохранения
        /// </summary>
        /// <returns></returns>
        public GameEventWatchState CreateState();
        
        /// <summary>
        /// Загружает сохранение
        /// </summary>
        /// <param name="state"></param>
        public void Restore(GameEventWatchState state);
        public void ChangeSettings(GameEventsSettings settings);
    }

    public class GameEventsWatch : IGameEventsWatch
    {
        private readonly IGameEventWatchByDistance distanceEventWatch;
        private readonly IGameEventsWatchByEnterLocation byEnterLocationEventsWatch;

        public GameEventsWatch(
            IGameEventWatchByDistance distanceEventWatch,
            IGameEventsWatchByEnterLocation byEnterLocationEventsWatch)
        {
            this.distanceEventWatch = distanceEventWatch;
            this.byEnterLocationEventsWatch = byEnterLocationEventsWatch;
        }

        public void Tick(LocationType location)
        {
            distanceEventWatch.Tick(location);
        }

        public void EnterLocationTick(LocationType location)
        {
            byEnterLocationEventsWatch.EnterLocationTick(location);
        }

        public GameEventWatchState CreateState()
        {
            return new GameEventWatchState()
            {
                GameEventWatchByDistanceState = distanceEventWatch.CreateState(),
                GameEventsWatchByEnterLocationState = byEnterLocationEventsWatch.CreateState()
            };
        }

        public void Restore(GameEventWatchState state)
        {
            distanceEventWatch.Restore(state.GameEventWatchByDistanceState);
            byEnterLocationEventsWatch.Restore(state.GameEventsWatchByEnterLocationState);
        }
        public void ChangeSettings(GameEventsSettings settings)
        
        {
            distanceEventWatch.ChangeSettings(settings);
            byEnterLocationEventsWatch.ChangeSettings(settings);
        }
    }
}