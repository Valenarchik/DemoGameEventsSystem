using System;
using System.Collections.Generic;
using System.Linq;
using TheRevenantsAge.GameEvents;

namespace TheRevenantsAge
{
    public interface IProbabilityCalculator
    {
        public float[] Calculate(IReadOnlyList<int> weights);
    }

    public class ProbabilityCalculator : IProbabilityCalculator
    {
        public float[] Calculate(IReadOnlyList<int> weights)
        {
            if (weights.Count == 0)
            {
                return Array.Empty<float>();
            }

            if (weights.All(weight => weight == 0))
            {
                var baseProbability = 1f / weights.Count;
                return Enumerable.Repeat(baseProbability, weights.Count).ToArray();
            }

            float totalWeight = weights.Sum(weight => weight);
            return weights.Select(weight => weight / totalWeight).ToArray();
        }
    }

    public static class ProbabilityCalculatorExtensions
    {
        public static (T, float)[] CalculateFor<T>(this IProbabilityCalculator calculator,
            IReadOnlyList<T> source,
            Func<T, int> weightSelector)
        {
            var weights = source.Select(weightSelector).ToArray();
            return source.Zip(calculator.Calculate(weights), (t, f) => (t,f)).ToArray();
        }

        public static (IGameEvent, float)[] CalculateForGameEvents(this IProbabilityCalculator calculator,
            IReadOnlyList<IGameEvent> source)
        {
            return calculator.CalculateFor(source, gameEvent => gameEvent.WeightChance);
        }
    }
}