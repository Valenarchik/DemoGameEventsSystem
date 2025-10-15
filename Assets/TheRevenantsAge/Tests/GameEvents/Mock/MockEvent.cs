using System.Collections.Generic;
using TheRevenantsAge.GameEvents;
using UnityEngine;

namespace TheRevenantsAge.Tests.GameEvents
{
    public class MockEvent: IGameEvent
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public Sprite Image { get; set; }
        public string Description { get; set; }
        public int WeightChance { get; set; }
        public IReadOnlyCollection<IGameEventAction> Actions { get; set; }

        public override string ToString()
        {
            return Title;
        }
    }
}