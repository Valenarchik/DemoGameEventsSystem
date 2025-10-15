using System;
using System.Collections.Generic;
using System.Linq;
using TheRevenantsAge.GameEvents;

namespace TheRevenantsAge
{
    /// <summary>
    /// Выбирает случайный элемент в соответствии с шансом-весом
    /// </summary>
    public interface IDice
    {
        public T Roll<T>(IReadOnlyList<T> source, Func<T, int> weightSelector);
    }

    public class Dice : IDice
    {
        private readonly IProbabilityIntervalsCalculator intervalsCalculator;
        private readonly IRandomService random;

        public Dice(
            IProbabilityIntervalsCalculator intervalsCalculator,
            IRandomService random)
        {
            this.intervalsCalculator = intervalsCalculator;
            this.random = random;
        }

        public T Roll<T>(IReadOnlyList<T> source, Func<T, int> weightSelector)
        {
            if (source is null || source.Count == 0)
            {
                throw new InvalidOperationException("Cant roll events because events array is null or empty!");
            }

            var weights = source
                .Select(weightSelector)
                .ToArray();
            
            var probabilityIntervals = intervalsCalculator.Calculate(weights)
                .Select((tuple, i) => (tuple.index, tuple.leftValue, i))
                .ToArray();
            
            var probability = random.Range(0f, 1f);

            var nearestInterval = probabilityIntervals
                .OrderBy(interval => Math.Abs(interval.leftValue - probability))
                .First();

            return probability <= nearestInterval.leftValue
                ? source[nearestInterval.index]
                : source[probabilityIntervals[nearestInterval.i + 1].index];
        }
    }

    public static class DiceExtensions
    {
        public static IGameEvent RollForGameEvents(this IDice dice, IReadOnlyList<IGameEvent> source)
        {
            return dice.Roll(source, gameEvent => gameEvent.WeightChance);
        }
    }
}