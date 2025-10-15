using System.Collections;
using NUnit.Framework;
using TheRevenantsAge.GameEvents;
using Zenject;

namespace TheRevenantsAge.Tests.GameEvents
{
    public class ProbabilityIntervalsCalculatorTests : ZenjectUnitTestFixture
    {
        [SetUp]
        public void CommonInstall()
        {
            Container.Bind<ProbabilityIntervalsCalculator>().AsSingle();
            Container.Bind<IProbabilityCalculator>().To<ProbabilityCalculator>().AsSingle();
        }

        [Test]
        [TestCaseSource(typeof(ProbabilityIntervalsCalculatorTestsData),
            nameof(ProbabilityIntervalsCalculatorTestsData.TestCases))]
        public void ProbabilityTests(int[] weights, (int, float)[] expected)
        {
            var calculator = Container.Resolve<ProbabilityIntervalsCalculator>();
            var actual = calculator.Calculate(weights);
            CollectionAssert.AreEqual(expected, actual);
        }
    }

    public class ProbabilityIntervalsCalculatorTestsData
    {
        public static IEnumerable TestCases
        {
            get
            {
                yield return new TestCaseData(new[] {1, 1, 1, 1}, new[] {(0, 0.25f), (1, 0.50f), (2, 0.75f), (3, 1f)})
                {
                    TestName = "Default sequence"
                };
                yield return new TestCaseData(new[] {0, 1, 1}, new[] {(1, 0.5f), (2, 1f)})
                {
                    TestName = "Ignore zero intervals begin"
                };
                yield return new TestCaseData(new[] {1, 0, 1}, new[] {(0, 0.5f), (2, 1f)})
                {
                    TestName = "Ignore zero intervals middle"
                };

                yield return new TestCaseData(new[] {1, 1, 0}, new[] {(0, 0.5f), (1, 1f)})
                {
                    TestName = "Ignore zero intervals end"
                };
            }
        }
    }
}