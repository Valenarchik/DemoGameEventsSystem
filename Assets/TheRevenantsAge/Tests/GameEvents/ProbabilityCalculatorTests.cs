using System.Collections;
using NUnit.Framework;
using TheRevenantsAge.GameEvents;
using Zenject;

namespace TheRevenantsAge.Tests.GameEvents
{
    public class ProbabilityCalculatorTests : ZenjectUnitTestFixture
    {
        [SetUp]
        public void CommonInstall()
        {
            Container.Bind<ProbabilityCalculator>().AsSingle();
        }

        [Test]
        [TestCaseSource(typeof(ProbabilityCalculatorTestsData), nameof(ProbabilityCalculatorTestsData.TestCases))]
        public void ProbabilityTests(int[] weights, float[] expected)
        {
            var calculator = Container.Resolve<ProbabilityCalculator>();
            var actual = calculator.Calculate(weights);
            CollectionAssert.AreEqual(expected, actual);
        }
    }

    public class ProbabilityCalculatorTestsData
    {
        public static IEnumerable TestCases
        {
            get
            {
                yield return new TestCaseData(new[] {0, 0, 0, 0}, new[] {0.25f, 0.25f, 0.25f, 0.25f})
                {
                    TestName = "All Zero"
                };
                yield return new TestCaseData(new[] {1, 1, 1, 1}, new[] {0.25f, 0.25f, 0.25f, 0.25f})
                {
                    TestName = "All One"
                };
                yield return new TestCaseData(new[] {0, 1}, new[] {0f, 1f})
                {
                    TestName = "Zero one"
                };
                yield return new TestCaseData(new[] {0}, new[] {1f})
                {
                    TestName = "One element - zero"
                };
                yield return new TestCaseData(new[] {1}, new[] {1f})
                {
                    TestName = "One element - number"
                };
                yield return new TestCaseData(new[] {1, 99}, new[] {0.01f, 0.99f})
                {
                    TestName = "One percent"
                };
            }
        }
    }
}