using System;
using System.Collections.Generic;
using System.Linq;

namespace TheRevenantsAge
{
    public interface IProbabilityIntervalsCalculator
    {
        public (int index, float leftValue)[] Calculate(IReadOnlyList<int> weights);
    }

    public class ProbabilityIntervalsCalculator : IProbabilityIntervalsCalculator
    {
        private readonly IProbabilityCalculator probabilityCalculator;

        public ProbabilityIntervalsCalculator(IProbabilityCalculator probabilityCalculator)
        {
            this.probabilityCalculator = probabilityCalculator;
        }

        public (int index, float leftValue)[] Calculate(IReadOnlyList<int> weights)
        {
            if (weights.Count == 0)
            {
                return Array.Empty<(int, float)>();
            }

            var probabilities = probabilityCalculator.Calculate(weights);
            var temp = new (int index, float leftValue, float probability)[weights.Count];
            temp[0] = (0, probabilities[0], probabilities[0]);
            
            for (var i = 1; i < probabilities.Length; i++)
            {
                temp[i] = (i, temp[i - 1].leftValue + probabilities[i], probabilities[i]);
            }

            return temp
                .Where(tuple => tuple.probability != 0)
                .Select(tuple => (tuple.index, tuple.leftValue))
                .ToArray();
        }
    }
}