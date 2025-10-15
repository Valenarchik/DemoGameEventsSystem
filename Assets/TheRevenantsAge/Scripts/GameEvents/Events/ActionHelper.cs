using System;

namespace TheRevenantsAge.GameEvents
{
    public class ActionHelper
    {
        protected float Random(float min, float max)
        {
            return UnityEngine.Random.Range(min, max);
        }

        protected int Random(int min, int max)
        {
            return UnityEngine.Random.Range(min, max);
        }

        protected bool Roll(float probably)
        {
            return Random(0f, 1f) < probably;
        }

        protected void Roll(float probably, Action trueAction, Action falseAction = null)
        {
            if (Roll(probably))
            {
                trueAction.Invoke();
            }
            else
            {
                falseAction?.Invoke();
            }
        }
    }
}