using System;

namespace TheRevenantsAge.GameEvents
{
    [Serializable]
    public class HpValueModifier : ValueModifier
    {
        public override float Modify(float value, float maxValue)
        {
            return ModifierMode switch
            {
                Mode.Absolute => Delta,
                Mode.Relative => value * Delta,
                Mode.RelativeToMax => value + maxValue * Delta,
                _ => throw new ArgumentOutOfRangeException()
            };
        }
    }
}