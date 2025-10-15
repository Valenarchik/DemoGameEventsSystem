using System;
using System.Collections.Generic;
using UnityEngine;

namespace TheRevenantsAge.GameEvents.Lazy
{
    public class LazyEvent : IGameEvent
    {
        private readonly Lazy<IGameEvent> lazyGameEvent;
        private readonly IGameEventFactory gameEventFactory;

        public LazyEvent(IGameEventFactory gameEventFactory)
        {
            this.gameEventFactory = gameEventFactory;
            this.lazyGameEvent = new Lazy<IGameEvent>(this.gameEventFactory.Create);
        }
        
        public string Id => gameEventFactory.Id;
        public int WeightChance => gameEventFactory.WeightChance;
        
        public string Title => lazyGameEvent.Value.Title;
        public Sprite Image => lazyGameEvent.Value.Image;
        public string Description => lazyGameEvent.Value.Description;
        public IReadOnlyCollection<IGameEventAction> Actions => lazyGameEvent.Value.Actions;
    }
}