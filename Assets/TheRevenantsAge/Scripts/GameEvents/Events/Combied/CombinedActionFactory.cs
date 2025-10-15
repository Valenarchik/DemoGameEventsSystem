using System;
using System.Collections.Generic;
using System.Linq;
using TheRevenantsAge.GameEvents.AtomicActions;
using UnityEngine;

namespace TheRevenantsAge.GameEvents.Combined
{
    [Serializable]
    public class CombinedActionFactory : IGameEventActionFactory
    {
        [SerializeField, HideInInspector] private string text;

        [SerializeField] private string name;
        [SerializeField] private EventChoiceType eventChoiceType;
        [SerializeField] private string customTooltipDescription;
        [SerializeField] private bool needShowTooltip;
        [SerializeField] private List<AtomicActionFactory> atomicActions;

        public IGameEventAction Create()
        {
            var lazyAction = new Lazy<IAtomicAction[]>(
                () => atomicActions.Where(factory => factory != null).Select(factory => factory.Create()).ToArray()
            );

            return new CombinedGameEventAction
            {
                ButtonTextSource = () => name,
                EventChoiceType = eventChoiceType,
                CustomTooltipDescriptionSource = () => customTooltipDescription,
                LazyAtomicActions = lazyAction,
                NeedShowTooltip = needShowTooltip,
            };
        }


        public void OnValidate()
        {
            text = name;
            if (string.IsNullOrEmpty(text))
            {
                text = "NoName";
            }
        }
    }

    public class CombinedGameEventAction : IGameEventAction
    {
        public Func<string> ButtonTextSource { get; set; }
        public Func<string> CustomTooltipDescriptionSource { get; set; }

        public Lazy<IAtomicAction[]> LazyAtomicActions { get; set; }

        public string ButtonText => ButtonTextSource();

        public string CustomTooltipDescription => CustomTooltipDescriptionSource();
        public bool NeedShowTooltip { get; set; }
        public EventChoiceType EventChoiceType { get; set; }
        public bool CanRise() => LazyAtomicActions.Value.All(action => action.CanRise());

        public void Rise()
        {
            foreach (var action in this.LazyAtomicActions.Value)
            {
                action.Rise();
            }
        }
    }
}