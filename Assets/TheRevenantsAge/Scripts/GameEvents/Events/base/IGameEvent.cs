using System.Collections.Generic;
using UnityEngine;

namespace TheRevenantsAge.GameEvents
{
    /// <summary>
    /// Игровое событие - это всплывающее окно с элементами выбора (Actions),
    /// каждый IGameEventAction разбит на IAtomicAction, простейшие события (получить урон, получить предмет),
    /// которые в свою очередь настраиваются через инспектор Unity
    /// </summary>
    public interface IGameEvent
    {
        public string Id { get; }
        public string Title { get; }
        public Sprite Image { get; }
        public string Description { get; }
        public int WeightChance { get; }
        public IReadOnlyCollection<IGameEventAction> Actions { get; }
    }
}