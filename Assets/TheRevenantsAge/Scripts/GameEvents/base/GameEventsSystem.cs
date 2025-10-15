using CustomUtilities.DataStructures;
using Zenject;

namespace TheRevenantsAge.GameEvents
{
    public class GameEventsSystem : MonoSingleton<GameEventsSystem>
    {
        [Inject] public IGameEventsWatch Watch { get; private set; }
        [Inject] public IGameEventsRepository Repository { get; private set; }
        [Inject] public IGameEventsInvoker Invoker { get; private set; }
        [Inject] public IDice Dice { get; private set; }

        public void ChangeSettings(GameEventsSettings settings)
        {
            Watch.ChangeSettings(settings);
        }
    }
}