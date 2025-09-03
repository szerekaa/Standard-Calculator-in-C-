using StandardCalculator;

namespace TestProject
{
    [TestClass]
    public class InputValueTests
    {

        [TestMethod]
        public void DefaultConstructor_SetsZero()
        {
            var input = new InputValue();
            Assert.AreEqual(0, input.ValueInNumber);
        }

        [TestMethod]
        public void CustomConstructor_SetsValues()
        {
            var input = new InputValue(123);
            Assert.AreEqual(123, input.ValueInNumber);
        }

        [TestMethod]
        public void DefaultConstructor_String_SetsZero()
        {
            var input = new InputValue();
            Assert.AreEqual(0, input.ValueInNumber);
        }

        [TestMethod]
        public void CustomConstructor_String_SetsValues()
        {
            var input = new InputValue("123");
            Assert.AreEqual(123, input.ValueInNumber);
        }

        [TestMethod]
        public void Invalid_String_SetsValues()
        {
            var input = new InputValue("aaaa");
            Assert.AreEqual(0, input.ValueInNumber);
        }

        [TestMethod]
        public void Decimal_String_SetsValues()
        {
            var input = new InputValue("1.2");
            Assert.AreEqual(1.2, input.ValueInNumber);
        }

        [TestMethod]
        public void Decimal_WithComma_String_SetsValues()
        {
            var input = new InputValue("1,2");
            Assert.AreEqual(12, input.ValueInNumber);
        }

        [TestMethod]
        public void Minus_String_SetsValues()
        {
            var input = new InputValue("-12");
            Assert.AreEqual(-12, input.ValueInNumber);
        }

        [TestMethod]
        public void MinusDecimal_String_SetsValues()
        {
            var input = new InputValue("-1.2");
            Assert.AreEqual(-1.2, input.ValueInNumber);
        }

    }
}
