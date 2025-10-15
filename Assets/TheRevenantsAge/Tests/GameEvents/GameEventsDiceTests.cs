using Moq;
using NUnit.Framework;
using TheRevenantsAge.GameEvents;
using Zenject;

namespace TheRevenantsAge.Tests.GameEvents
{
    public class GameEventsDiceTests : ZenjectUnitTestFixture
    {
        private readonly MockRandomService random = new();

        [SetUp]
        public void CommonInstall()
        {
            Container.Bind<IProbabilityCalculator>().To<ProbabilityCalculator>().AsSingle();
            Container.Bind<IProbabilityIntervalsCalculator>().To<ProbabilityIntervalsCalculator>().AsSingle();
            Container.Bind<Dice>().AsSingle();
            Container.Bind<IRandomService>().FromInstance(random);
        }

        [Test]
        public void DiceTests()
        {
            var gameEvents = new[]
            {
                Mock.Of<IGameEvent>(gameEvent => gameEvent.WeightChance == 0),
                Mock.Of<IGameEvent>(gameEvent => gameEvent.WeightChance == 1),
                Mock.Of<IGameEvent>(gameEvent => gameEvent.WeightChance == 0),
                Mock.Of<IGameEvent>(gameEvent => gameEvent.WeightChance == 0),
                Mock.Of<IGameEvent>(gameEvent => gameEvent.WeightChance == 0),
                Mock.Of<IGameEvent>(gameEvent => gameEvent.WeightChance == 1),
            };
            var dice = Container.Resolve<Dice>();

            random.Return = 0;
            Assert.AreEqual(gameEvents[1], dice.RollForGameEvents(gameEvents));
            random.Return = 0.001f;
            Assert.AreEqual(gameEvents[1], dice.RollForGameEvents(gameEvents));
            random.Return = 0.50f;
            Assert.AreEqual(gameEvents[1], dice.RollForGameEvents(gameEvents));
            random.Return = 0.51f;
            Assert.AreEqual(gameEvents[^1], dice.RollForGameEvents(gameEvents));
            random.Return = 1f;
            Assert.AreEqual(gameEvents[^1], dice.RollForGameEvents(gameEvents));
        }
    }
}