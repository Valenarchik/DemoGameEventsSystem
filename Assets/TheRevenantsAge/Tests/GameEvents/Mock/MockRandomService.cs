using TheRevenantsAge.GameEvents;

namespace TheRevenantsAge.Tests.GameEvents
{
    public class MockRandomService : IRandomService
    {
        public float Return { get; set; }

        public float Range(float minInclusive, float maxInclusive)
        {
            return Return;
        }

        public int Range(int minInclusive, int maxExclusive)
        {
            return (int) Return;
        }
    }
}