using StandardCalculator;
using static StandardCalculator.Functions;

namespace TestProject
{
    [TestClass]
    public class CalculatorEngineSquareTests
    {
        [TestMethod]
        public void Square_OneNumber_ReturnsCorrectResult()
        {
            CalculatorEngine.Calculate(out var result, new InputValue("5"), null, Function.Square);
            Assert.AreEqual("25", result);
        }

        [TestMethod]
        public void Square_FirstNumber_Null_ReturnsNone()
        {
            CalculatorEngine.Calculate(out var result, null, new InputValue("5"), Function.Square);
            Assert.AreEqual("", result);
        }
    }
}
