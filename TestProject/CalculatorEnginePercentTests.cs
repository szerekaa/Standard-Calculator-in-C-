using StandardCalculator;
using static StandardCalculator.Functions;

namespace TestProject
{
    [TestClass]
    public class CalculatorEnginePercentTests
    {
        [TestMethod]
        public void Percent_CalculatesCorrectly()
        {
            CalculatorEngine.Calculate(out var result, new InputValue("200"), new InputValue("10"), Function.Percent);
            Assert.AreEqual("20", result); // 200 * 10 / 100
        }

        [TestMethod]
        public void Percent_WithZeroSecondInput_ReturnsZero()
        {
            CalculatorEngine.Calculate(out var result, new InputValue("200"), new InputValue("0"), Function.Percent);
            Assert.AreEqual("0", result);
        }
    }
}
