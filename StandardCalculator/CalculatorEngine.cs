using static StandardCalculator.Functions;

namespace StandardCalculator
{
    public class CalculatorEngine
    {
        /// <summary>
        /// Performs a calculation based on the specified <see cref="Function"/> 
        /// using the given input values and returns the result as a string.
        /// </summary>
        /// <param name="resultValue">
        /// The output string that will contain the result of the calculation, 
        /// or "Error" in case of invalid operations (e.g., division by zero).
        /// </param>
        /// <param name="firstInput">
        /// The first input value used in the calculation. 
        /// For unary operations (e.g., Square), only this parameter is required.
        /// </param>
        /// <param name="secondInput">
        /// The second input value used in the calculation. 
        /// This is required for binary operations (e.g., Plus, Minus, Division, Multiplication, Percent).
        /// </param>
        /// <param name="function">
        /// The mathematical operation to perform, defined by the <see cref="Function"/> enum.
        /// Supported operations include Plus, Minus, Division, Multiplication, Percent, and Square.
        /// </param>
        public static void Calculate(out string resultValue, InputValue firstInput, InputValue secondInput, Function function)
        {
            resultValue = string.Empty;
            if (firstInput is null && secondInput is null) { return; }
            switch (function)
            {
                case Function.Plus:
                    resultValue = (firstInput.ValueInNumber + secondInput.ValueInNumber).ToString();
                    break;
                case Function.Minus:
                    resultValue = (firstInput.ValueInNumber - secondInput.ValueInNumber).ToString();
                    break;
                case Function.Division:
                    if (secondInput.ValueInNumber == 0)
                    {
                        resultValue = "Error";
                        return;
                    }
                    resultValue = (firstInput.ValueInNumber / secondInput.ValueInNumber).ToString();
                    break;
                case Function.Multiplication:
                    resultValue = (firstInput.ValueInNumber * secondInput.ValueInNumber).ToString();
                    break;
                case Function.Percent:
                    resultValue = ((firstInput.ValueInNumber * secondInput.ValueInNumber) / 100f).ToString();
                    break;

                case Function.Square:
                    if (firstInput is null) return;
                    resultValue = (firstInput.ValueInNumber * firstInput.ValueInNumber).ToString();
                    break;
                default:
                    return;
            }
        }

        /// <summary>
        /// Returns the Function enum value depending on which button has been pressed. 
        /// </summary>
        /// <param name="name">The pressed buttons name.</param>
        /// <returns>Function enum</returns>
        public static Function GetFunction(string name)
        {
            switch (name)
            {
                case "/": return Function.Division;
                case "*": return Function.Multiplication;
                case "+": return Function.Plus;
                case "-": return Function.Minus;
                default:
                    return Function.None;
            }
        }
    }
}