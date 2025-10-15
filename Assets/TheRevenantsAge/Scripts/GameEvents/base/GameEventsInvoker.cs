using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;


namespace TheRevenantsAge.GameEvents
{
    public interface IGameEventsInvoker
    {
        public void RiseEvent([NotNull] IGameEvent gameEvent);
        public void RiseEventLate([NotNull] IGameEvent gameEvent, uint turnsBeginActivate);
        public event Action<IGameEvent> EventInvoked;
    }

    public class GameEventsInvoker : MonoBehaviour, IGameEventsInvoker
    {
        [Header("References")]
        // [SerializeField] private GameEventUI bigEventDrawer;
        // [SerializeField] private GameEventUI smallEventDrawer;
        [SerializeField] private RectTransform eventsCanvas;
        
        private readonly List<LateEvent> lateEvents = new();
        private readonly Queue<IGameEvent> runningEvents = new();
        private IGameEvent currentRunningEvent;
        public event Action<IGameEvent> EventInvoked;

        private void OnEnable()
        {
            //TurnController.TurnStarted += OnTurnStart;
        }

        private void OnDisable()
        {
            //TurnController.TurnStarted -= OnTurnStart;
        }

        public void RiseEvent(IGameEvent gameEvent)
        {
            if (gameEvent == null)
            {
                throw new ArgumentNullException(nameof(gameEvent));
            }

            if (currentRunningEvent == null && runningEvents.Count == 0)
            {
                EventInvoked?.Invoke(gameEvent);
                //IncidentsHandler.Instance.InvokeDrawBigIncident(BigIncidentType.Event, () => _RiseEvent(gameEvent));
            }
            else
            {
                
                runningEvents.Enqueue(gameEvent);
            }
        }
        
        private void _RiseEvent(IGameEvent gameEvent)
        {
            if (gameEvent == null)
            {
                throw new ArgumentNullException(nameof(gameEvent));
            }

            // var gameEventObj = gameEvent.Actions.Count > 1 ? bigEventDrawer : smallEventDrawer;
            // gameEventObj.gameObject.SetActive(true);
            // gameEventObj.Initialize(gameEvent);
            // gameEventObj.AllClosed.AddListener(InvokeNextEvent);
            currentRunningEvent = gameEvent;
        }

        public void RiseEventLate([NotNull] IGameEvent gameEvent, uint turnsBeginActivate)
        {
            if (gameEvent == null)
            {
                throw new ArgumentNullException(nameof(gameEvent));
            }

            if (turnsBeginActivate == 0)
            {
                RiseEvent(gameEvent);
            }
            else
            {
                lateEvents.Add(new LateEvent(gameEvent, turnsBeginActivate));
            }
        }

        private void OnTurnStart()
        {
            var removedEvents = new HashSet<LateEvent>();
            foreach (var item in lateEvents)
            {
                if (item.turnsBeginActivate == 0)
                {
                    RiseEvent(item.gameEvent);
                    removedEvents.Add(item);
                }
                else
                {
                    item.turnsBeginActivate--;
                }
            }

            lateEvents.RemoveAll(x => removedEvents.Contains(x));
        }

        private void InvokeNextEvent()
        {
            if (runningEvents.Count == 0)
            {
                currentRunningEvent = null;
                return;
            }
            _RiseEvent(runningEvents.Dequeue());
        }

        private class LateEvent
        {
            public readonly IGameEvent gameEvent;
            public uint turnsBeginActivate;

            public LateEvent(IGameEvent gameEvent, uint turnsBeginActivate)
            {
                this.gameEvent = gameEvent;
                this.turnsBeginActivate = turnsBeginActivate;
            }
        }
    }
}