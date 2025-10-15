using System;
using System.Collections.Generic;
using System.Linq;
using CustomUtilities.Attributes;
using UnityEngine;

namespace TheRevenantsAge.GameEvents.Combined
{
    [CreateAssetMenu(menuName = "Events/CombinedEvent")]
    public class StaticCombinedEventFactory : ScriptableGameEventFactory, IGameEventFactory
    {
        [SerializeField] private string id;

        [SerializeField] private string eventName;
        [SerializeField] private string eventDescription;
        [SerializeField] private Sprite image;
        [SerializeField, Range(0, 1000)] private int weight = 1;
        [SerializeField, NamedArray("text")] private List<CombinedActionFactory> actions;
        public override string Id => name;
        public override int WeightChance => weight;

        private void OnEnable()
        {
#if UNITY_EDITOR
            if (Application.isEditor)
            {
                if (string.IsNullOrEmpty(id))
                {
                    id = name;
                }
            }
#endif
        }

        private void OnValidate()
        {
            foreach (var action in actions.Where(action => action != null))
            {
                action.OnValidate();
            }
        }

        public override IGameEvent Create()
        {
            return new CombinedEvent
            {
                Id = id,
                WeightChance = weight,
                Image = image,
                TitleSource = () => eventName,
                DescriptionSource = () => eventDescription,
                LazyAction = new Lazy<IReadOnlyCollection<IGameEventAction>>(() => actions.Select(factory => factory.Create()).ToArray())
            };
        }
    }

    public class CombinedEvent : IGameEvent
    {
        public string Id { get; set; } = string.Empty;
        public int WeightChance { get; set; } = 0;
        public Sprite Image { get; set; }

        public Func<string> TitleSource { get; set; }
        public Func<string> DescriptionSource { get; set; }
        
        public Lazy<IReadOnlyCollection<IGameEventAction>> LazyAction { get; set; }


        public string Title => TitleSource();
        public string Description => DescriptionSource();
        public IReadOnlyCollection<IGameEventAction> Actions => LazyAction.Value;
    }
}