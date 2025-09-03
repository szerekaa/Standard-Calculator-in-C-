using StandardCalculator;
using static StandardCalculator.Functions;

namespace TestProject
{
    [TestClass]
    public class GetFunction_Tests
    {
        [DataTestMethod]
        [DataRow("/", Function.Division)]
        [DataRow("*", Function.Multiplication)]
        [DataRow("+", Function.Plus)]
        [DataRow("-", Function.Minus)]
        public void GetFunction_ValidOperator_ReturnsExpectedFunction(string input, Function expected)
        {
            var result = CalculatorEngine.GetFunction(input);
            Assert.AreEqual(expected, result);
        }

        [DataTestMethod]
        [DataRow("x")]       // Common alt symbol for multiplication
        [DataRow("%")]       // Modulo, not supported
        [DataRow("^")]       // Power, not supported
        [DataRow("=")]       // Equal sign
        [DataRow("÷")]       // Unicode division sign
        [DataRow(null)]      // Null input
        [DataRow("")]        // Empty string
        [DataRow(" ")]       // Whitespace
        [DataRow("random")]  // Completely unrelated string
        public void GetFunction_InvalidInput_ReturnsNone(string input)
        {
            var result = CalculatorEngine.GetFunction(input);
            Assert.AreEqual(Function.None, result);
        }

        [TestMethod]
        public void GetFunction_CaseSensitivity_ReturnsNoneForLetters()
        {
            var inputs = new[] { "a", "A", "plus", "MINUS" };

            foreach (var input in inputs)
            {
                Assert.AreEqual(Function.None, CalculatorEngine.GetFunction(input));
            }
        }

        [TestMethod]
        public void GetFunction_WhitespaceAroundOperator_ReturnsNone()
        {
            var inputs = new[] { " +", "+ ", " / ", "   *   " };

            foreach (var input in inputs)
            {
                Assert.AreEqual(Function.None, CalculatorEngine.GetFunction(input));
            }
        }
    }
}
