using System;
using System.Collections;
using NUnit.Framework;
using TheRevenantsAge.GameEvents;
using Zenject;

namespace TheRevenantsAge.Tests.GameEvents
{
    public class GameEventsRepositoryTests : ZenjectUnitTestFixture
    {
        private readonly MockRandomService random = new();

        [SetUp]
        public void CommonInstall()
        {
            Container.Bind<IProbabilityCalculator>().To<ProbabilityCalculator>().AsSingle();
            Container.Bind<IProbabilityIntervalsCalculator>().To<ProbabilityIntervalsCalculator>().AsSingle();
            Container.Bind<IDice>().To<Dice>().AsSingle();
            Container.Bind<IRandomService>().FromInstance(random);
            Container.Bind<GameEventsRepository>().AsSingle();
        }

        [Test]
        public void CommonGet()
        {
            var storage = CommonStorage(out var repository);
            Assert.AreEqual(storage.Find("common1"), repository.Get("common1"));
        }

        [Test]
        public void GetThrowException()
        {
            var storage = CommonStorage(out var repository);
            Assert.Throws<Exception>(() => repository.Get("unknown"));
        }

        [Test]
        public void CommonFind()
        {
            var storage = CommonStorage(out var repository);
            Assert.AreEqual(storage.Find("common1"), repository.Find("common1"));
        }

        [Test]
        public void NotFind()
        {
            var storage = CommonStorage(out var repository);
            Assert.AreEqual(null, repository.Find("unknown"));
        }

        [Test]
        [TestCaseSource(typeof(GameEventsRepositoryTestsData), nameof(GameEventsRepositoryTestsData.TestCases))]
        public void GetEventsByPeriodAndLocationTest(
            MockStorage storage,
            LocationType locationType,
            GameEventPeriod period,
            IGameEvent[] excepted)
        {
            Container.Bind<IGameEventsStorage>().FromInstance(storage);
            Container.Bind<IGameEventsLocationStorage>().FromInstance(storage);
            Container.Bind<IGameEventsPeriodStorage>().FromInstance(storage);
            var repository = Container.Resolve<GameEventsRepository>();
        }

        private MockStorage CommonStorage(out GameEventsRepository repository)
        {
            var storage = MockStorage.BigStorage;
            Container.Bind<IGameEventsStorage>().FromInstance(storage);
            Container.Bind<IGameEventsLocationStorage>().FromInstance(storage);
            Container.Bind<IGameEventsPeriodStorage>().FromInstance(storage);
            repository = Container.Resolve<GameEventsRepository>();
            return storage;
        }
    }

    public class GameEventsRepositoryTestsData
    {
        public static IEnumerable TestCases
        {
            get
            {
                var bigStorage = MockStorage.BigStorage;
                yield return new TestCaseData(
                    bigStorage,
                    LocationType.Forest,
                    GameEventPeriod.Low,
                    new[] {bigStorage.Find("common2"), bigStorage.Find("forest1"), bigStorage.Find("forest2")})
                {
                    TestName = "Big storage test"
                };
            }
        }
    }
}