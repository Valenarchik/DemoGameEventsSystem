using System;
using UnityEngine;

namespace TheRevenantsAge.GameEvents
{
    [Serializable]
    public class ValueModifier
    {
        [field: SerializeField] public Mode ModifierMode { get; set; }
        [field: SerializeField] public float Delta { get; set; }

        public virtual float Modify(float value, float maxValue)
        {
            return ModifierMode switch
            {
                Mode.Absolute => value + Delta,
                Mode.Relative => value * Delta,
                Mode.RelativeToMax => value + maxValue * Delta,
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        public enum Mode
        {
            Absolute,
            Relative,
            RelativeToMax
        }
    }
}