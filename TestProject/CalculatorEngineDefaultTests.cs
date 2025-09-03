using StandardCalculator;
using static StandardCalculator.Functions;

namespace TestProject
{
    [TestClass]
    public class CalculatorEngineDefaultTests
    {
        [TestMethod]
        public void UnknownFunction_ReturnsEmpty()
        {
            CalculatorEngine.Calculate(out var result, new InputValue("5"), new InputValue("3"), (Function)999);
            Assert.AreEqual(string.Empty, result);
        }
    }
}
