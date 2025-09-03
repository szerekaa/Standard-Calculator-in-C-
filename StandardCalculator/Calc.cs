using System;
using System.Windows.Forms;
using static StandardCalculator.Functions;

namespace StandardCalculator
{
    public partial class Calculator : Form
    {
        private InputValue FirstInput = null;
        private InputValue SecondInput = null;
        private Function Function = Function.None;
        private bool EnterHasbeenPressed = false;

        /// <summary>
        /// Updates the calculators display with the current value that has been pressed. This is only triggered by number buttons 
        /// (1,2,3,4,5,6,7,8,9,0) and the decimal button (.).
        /// If the enter button hs been previously pressed, it deleted the current value on the display and only
        /// after this adds the currently pressed value. This is mandatory in case previously the result of an equasion has been displayed
        /// and the user wants to start a new equaaion. 
        /// Handles the case in which the user presses the decimal button multiple times in one number.
        /// </summary>
        /// <param name="value">The introduced value to be displayed.</param>
        private void UpdateNumberOnDisplay(string value)
        {
            if (EnterHasbeenPressed == true)
            {
                NullEverything();
                EnterHasbeenPressed = false;
            }
            if (value == "." && calculatorDisplay.Text.Contains("."))
            {
                return;
            }
            UpdateTextBox(calculatorDisplay.Text + value);
        }

        /// <summary>
        /// Setes the calculators display value to a new value.
        /// </summary>
        /// <param name="value">Value to be added to the display.</param>
        private void UpdateTextBox(string value) => calculatorDisplay.Text = value;

        /// <summary>
        /// Updates the calculator displayed with the pressed number. 
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">Event data.</param>
        private void NumberButton_Click(object sender, EventArgs e)
        {
            if (sender is Button button)
            {
                UpdateNumberOnDisplay(button.Text);
            }
        }

        /// <summary>
        /// Updates calculator with a point, which stands for decimal value, when this this button is pressed.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">Event data.</param>
        private void Button_Point_Click(object sender, EventArgs e)
        {
            UpdateNumberOnDisplay(".");
        }

        /// <summary>
        /// Handles 3 cases when the minus button is pressed. The calculator display will be updated accosring to the cases.
        /// Case 1: 
        /// The minus button is pressed first, when the user wants to create a number smaller than 0 as the first number in the equasion.
        /// In this case the minus sign is added to the calculator's display and the user can introduce numbers after. 
        /// Case 2:
        /// The minus button is pressed as the desired function to be completed.
        /// In this case the minus is saved as the function, the display will not be updated with the minus sign. 
        /// Case 3:
        /// The minus button is pressed, when the user wants to create a number smaller than 0 as the second number in the equasion.
        /// In this case the minus sign is added to the calculator's display and the user can introduce numbers after. 
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">Event data.</param>
        private void OperatorButton_Click_Minus(object sender, EventArgs e)
        {
            //Case 1
            if (FirstInput is null && string.IsNullOrEmpty(calculatorDisplay.Text))
            {
                UpdateTextBox("-");
                return;
            }
            //Case 2
            if (FirstInput != null && Function != Function.None)
            {
                UpdateTextBox("-");
                return;
            }
            //Case 3
            if (FirstInput is null)
                UpdateFirstNumber(calculatorDisplay.Text);
            else
                UpdateFirstNumber(calculatorDisplay.Text, true);

            Function = Function.Minus;
            UpdateTextBox(string.Empty);
        }

        /// <summary>
        /// This event is accessed when the user presses one of the function buttons: Plus, Multiplication, Division.
        /// Saves the previously introduced numbers, which are qurrently displayed on the calculator display as the first number.
        /// Saves the pressed button as the Function. 
        /// Clears the calculator's display for the second number to be introduced. 
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">Event data.</param>
        private void OperatorButton_Click(object sender, EventArgs e)
        {
            if (sender is Button button)
            {
                if (FirstInput is null)
                    UpdateFirstNumber(calculatorDisplay.Text);
                else
                    UpdateFirstNumber(calculatorDisplay.Text, true);

                Function = CalculatorEngine.GetFunction(button.Text);
                UpdateTextBox(string.Empty);
            }
        }

        /// <summary>
        /// Handles the logic when the Percent (%) button is pressed on the calculator.  
        /// The behavior depends on the context in which the button is pressed:
        ///
        /// Case 1: Percent used as a standalone function (after entering only the first number).  
        /// - In this case, the percent operation applies directly to the first number.  
        /// - The display is cleared, allowing the user to enter the second number.  
        /// - Example: `200 % 10` → `200 × 0.10 = 20`.
        ///
        /// Case 2: Percent used after both numbers are entered.  
        /// - If the operation is addition or subtraction, the second number is treated as a percentage of the first number.  
        ///   Example: `200 + 10 %` → `200 + (200 × 10 / 100) = 220`.  
        /// - If the operation is multiplication or division, the percentage is interpreted as its decimal equivalent.  
        ///   Example: `200 × 10 %` → `200 × 0.10 = 20`.  
        /// - In this case, the display is updated with the final result, and the calculation is treated as if the Enter button was pressed.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">Event data.</param>
        private void Button_Percent_Click(object sender, EventArgs e)
        {
            if (FirstInput is null)
            {
                UpdateFirstNumber(calculatorDisplay.Text);
                Function = Function.Percent;
                UpdateTextBox(string.Empty);
                return;
            }
            if (FirstInput != null && Function != Function.None)
            {
                if (Function is Function.Plus || Function is Function.Minus)
                {
                    UpdateSecondNumber(calculatorDisplay.Text);
                    CalculatorEngine.Calculate(out string secondNumberUpdated, FirstInput, SecondInput, Function.Percent);
                    UpdateSecondNumber(secondNumberUpdated);
                }
                else if (Function is Function.Division || Function is Function.Multiplication)
                {
                    UpdateSecondNumber(calculatorDisplay.Text);
                    CalculatorEngine.Calculate(out string secondNumberUpdated, SecondInput, new InputValue(100), Function.Division);
                    UpdateSecondNumber(secondNumberUpdated);
                }

                CalculatorEngine.Calculate(out string resultValue, FirstInput, SecondInput, Function);
                UpdateTextBox(resultValue);
                FirstInput = null;
                SecondInput = null;
                EnterHasbeenPressed = true;
            }
        }

        /// <summary>
        /// Handles the logic when the Square (X"2) button is pressed on the calculator.  
        /// The behavior depends on the context in which the button is pressed:
        /// Case 1: TODO
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">Event data.</param>
        private void Button_Square_Click(object sender, EventArgs e)
        {
            if (FirstInput != null && SecondInput != null)
            {
                return;
            }
            if (SecondInput is null)
            {
                UpdateSecondNumber(calculatorDisplay.Text);
                CalculatorEngine.Calculate(out string resultValue, SecondInput, null, Function.Square);
                UpdateTextBox(resultValue.ToString());
                UpdateSecondNumber(calculatorDisplay.Text);
                return;
            }

            if (FirstInput is null)
            {
                UpdateFirstNumber(calculatorDisplay.Text);
            }
            else
            {
                UpdateFirstNumber(calculatorDisplay.Text, true);
            }

            CalculatorEngine.Calculate(out string resultValue2, FirstInput, null, Function.Square);
            UpdateTextBox(resultValue2.ToString());
            UpdateFirstNumber(calculatorDisplay.Text);
            SecondInput = null;
        }

        /// <summary>
        ///  Handles the logic when the Equal (=) button is pressed on the calculator. 
        ///  The first number should be already procided, if not returns nothing. The same applies with the funciton. 
        ///  Updates the second number with the current value on the calculator' display.
        ///  Uses <see cref="CalculatorEngine.Calculate(string, string, Function)"/> to perform the calculation.
        ///  Displays the result on the calculators display and sets the global EnterHasbeenPressed parameter to true.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">Event data.</param>
        private void Button_Equal_Click(object sender, EventArgs e)
        {
            if (FirstInput is null || Function is Function.None) return;

            UpdateSecondNumber(calculatorDisplay.Text);

            CalculatorEngine.Calculate(out string resultValue, FirstInput, SecondInput, Function);
            UpdateTextBox(resultValue);
            FirstInput = null;
            SecondInput = null;
            EnterHasbeenPressed = true;
        }

        /// <summary>
        /// Updates the first number with the introduced strings double value. If the nullValue boolean is true, calls the empty InputValue constructor.
        /// </summary>
        /// <param name="stringValue">String value whoch will be parsed into a double.</param>
        /// <param name="nullValue">Boolean value, if true the FirstInput parameter will equal the default InputValue.</param>
        private void UpdateFirstNumber(string stringValue, bool nullValue = false)
        {
            if (nullValue)
            {
                FirstInput = new InputValue();
                return;
            }

            FirstInput = new InputValue(stringValue);
        }

        /// <summary>
        /// Updates the second number with the introduced strings double value. 
        /// If the nullValue boolean is true or the stringValue is empty or "", calls the empty InputValue constructor.
        /// </summary>
        /// <param name="stringValue">String value whoch will be parsed into a double.</param>
        /// <param name="nullValue">Boolean value, if true the SecondInput parameter will equal the default InputValue.</param>
        private void UpdateSecondNumber(string stringValue, bool nullValue = false)
        {
            if (nullValue || string.IsNullOrEmpty(stringValue))
            {
                SecondInput = new InputValue();
                return;
            }
            SecondInput = new InputValue(stringValue);
        }

        /// <summary>
        ///  Handles the logic when the delete (DEL) button is pressed on the calculator. 
        /// Sets all parameters to null or default value.
        /// </summary>
        /// <param name="stringValue">String value which will be parsed into a double.</param>
        /// <param name="nullValue">Boolean value, if true the SecondInput parameter will equal the default InputValue.</param>
        private void Button_Delete_Click(object sender, EventArgs e)
        {
            NullEverything();
        }

        /// <summary>
        /// Sets all parameters to null or default value.
        /// </summary>
        private void NullEverything()
        {
            calculatorDisplay.Text = string.Empty;
            FirstInput = null;
            SecondInput = null;
            Function = default;
            EnterHasbeenPressed = false;
            Function = Function.None;
        }

        /// <summary>
        /// Initializes the Calculator interface.
        /// </summary>
        public Calculator()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Loads the calculator.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">Event data.</param>
        private void Calc_Load(object sender, EventArgs e)
        { }
    }
}