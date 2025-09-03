using StandardCalculator;
using static StandardCalculator.Functions;

namespace TestProject
{
    [TestClass]
    public class CalculatorEngineEdgeCaseTests
    {
        [TestMethod]
        public void Division_ByZero_ReturnsError()
        {
            CalculatorEngine.Calculate(out var result, new InputValue("10"), new InputValue("0"), Function.Division);
            Assert.AreEqual("Error", result);
        }

        [TestMethod]
        public void Minus_NegativeNumbers_ReturnsCorrectResult()
        {
            CalculatorEngine.Calculate(out var result, new InputValue("-5"), new InputValue("-3"), Function.Minus);
            Assert.AreEqual("-2", result);
        }

        [TestMethod]
        public void Minus_NegativeNumbers2_ReturnsCorrectResult()
        {
            CalculatorEngine.Calculate(out var result, new InputValue("-5"), new InputValue("3"), Function.Minus);
            Assert.AreEqual("-8", result);
        }

        [TestMethod]
        public void Multiplication_LargeNumbers_ReturnsCorrectResult()
        {
            CalculatorEngine.Calculate(out var result, new InputValue("1000000"), new InputValue("1000000"), Function.Multiplication);
            Assert.AreEqual("1000000000000", result);
        }

        [TestMethod]
        public void Square_LargeNumbers_ReturnsCorrectResult()
        {
            CalculatorEngine.Calculate(out var result, new InputValue("1000000"), new InputValue("1_000_000"), Function.Square);
            Assert.AreEqual("1000000000000", result);
        }

        [TestMethod]
        public void NullValues_Fail()
        {
            CalculatorEngine.Calculate(out var result,null, null, Function.Plus);
            Assert.AreEqual("", result);

            CalculatorEngine.Calculate(out var result2, null, null, Function.Minus);
            Assert.AreEqual("", result2);
        }

    }
}
