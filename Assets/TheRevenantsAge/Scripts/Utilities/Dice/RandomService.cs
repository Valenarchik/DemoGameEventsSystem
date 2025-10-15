using UnityEngine;

namespace TheRevenantsAge
{
    public interface IRandomService
    {
        public float Range(float minInclusive, float maxInclusive);
        public int Range(int minInclusive, int maxExclusive);

        public float Range01() => Range(0f, 1f);
    }
    
    public class RandomService: IRandomService
    {
        public float Range(float minInclusive, float maxInclusive)
        {
            return Random.Range(minInclusive, maxInclusive);
        }

        public int Range(int minInclusive, int maxExclusive)
        {
            return Random.Range(minInclusive, maxExclusive);
        }
    }
}