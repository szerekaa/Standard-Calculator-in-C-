using StandardCalculator;
using static StandardCalculator.Functions;

namespace TestProject
{
    [TestClass]
    public sealed class CalculatorEngineTests
    {
        [TestMethod]
        public void Plus_TwoNumbers_ReturnsCorrectResult()
        {
            CalculatorEngine.Calculate(out var result, new InputValue("5"), new InputValue("3"), Function.Plus);
            Assert.AreEqual("8", result);
        }

        [TestMethod]
        public void Minus_TwoNumbers_ReturnsCorrectResult()
        {
            CalculatorEngine.Calculate(out var result, new InputValue("5"), new InputValue("3"), Function.Minus);
            Assert.AreEqual("2", result);
        }

        [TestMethod]
        public void Multiplication_TwoNumbers_ReturnsCorrectResult()
        {
            CalculatorEngine.Calculate(out var result, new InputValue("5"), new InputValue("3"), Function.Multiplication);
            Assert.AreEqual("15", result);
        }

        [TestMethod]
        public void Division_TwoNumbers_ReturnsCorrectResult()
        {
            CalculatorEngine.Calculate(out var result, new InputValue("10"), new InputValue("2"), Function.Division);
            Assert.AreEqual("5", result);
        }

        [TestMethod]
        public void Square_TwoNumbers_ReturnsCorrectResult()
        {
            CalculatorEngine.Calculate(out var result, new InputValue("10"), null, Function.Square);
            Assert.AreEqual("100", result);
        }
    }
}
