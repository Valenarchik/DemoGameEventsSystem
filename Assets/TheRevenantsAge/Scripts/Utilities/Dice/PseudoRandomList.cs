using System.Collections;
using System.Collections.Generic;
using System.Linq;

using Random = System.Random;

namespace TheRevenantsAge
{
    public class PseudoRandomList<T>
    {
        private static Random rnd = new ();
        
        private IReadOnlyList<T> variants;
        private int nonRepeatableCount;
        
        private readonly Queue<T> previousVariants;
        
        public PseudoRandomList(IEnumerable<T> variants, int nonRepeatableCount = 1)
        {
            this.variants = variants.ToList();
            previousVariants = new Queue<T>(nonRepeatableCount);
            this.nonRepeatableCount = nonRepeatableCount;
        }

        public T GetRandomElement()
        {
            if (variants is null || variants.Count == 0)
            {
                return default;
            }

            var possibleVariants = variants.Except(previousVariants).ToArray();
            var resultItem = possibleVariants[rnd.Next(possibleVariants.Length)];
            previousVariants.Enqueue(resultItem);
            
            if (previousVariants.Count > nonRepeatableCount)
            {
                previousVariants.Dequeue();
            }

            return resultItem;
        }
    }
}
