using TheRevenantsAge.GameEvents.Combined;

namespace TheRevenantsAge.GameEvents
{
    public interface IGameEventAction
    {
        public string ButtonText { get; }
        public EventChoiceType EventChoiceType { get; }
        public string CustomTooltipDescription { get; }

        public bool NeedShowTooltip { get; }
        public bool CanRise();
        public void Rise();
    }
}