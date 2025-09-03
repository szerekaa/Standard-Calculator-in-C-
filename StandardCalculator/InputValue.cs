using System.Globalization;

namespace StandardCalculator
{
    /// <summary>
    /// This class is used to store the intoduced string number values as a numeric data.
    /// </summary>
    public class InputValue
    {
        /// <summary>
        /// InputValue empty constructor. The value will be 0. 
        /// </summary>
        public InputValue()
        {
            ValueInNumber = 0;
        }

        /// <summary>
        /// Creates a new InputValue form the input double.
        /// </summary>
        /// <param name="valueInNumber">The value to use as ValueInNumber</param>
        public InputValue(double valueInNumber)
        {
            ValueInNumber = valueInNumber;
        }

        /// <summary>
        /// Creates a new InputValue form the input double.
        /// </summary>
        /// <param name="valueInString">String value to be parsed into a double.</param>
        public InputValue(string valueInString)
        {
            if (double.TryParse(valueInString, NumberStyles.Any, CultureInfo.InvariantCulture, out double result))
            {
                ValueInNumber = result;
            }
            else
            {
                ValueInNumber = 0;
            }
        }

        /// <summary>
        /// Introduced number value.
        /// </summary>
        public double ValueInNumber { get; set; }
    }
}