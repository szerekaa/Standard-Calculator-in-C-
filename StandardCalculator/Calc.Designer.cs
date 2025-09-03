namespace StandardCalculator
{
    partial class Calculator
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.calculatorDisplay = new System.Windows.Forms.RichTextBox();
            this.button_7 = new System.Windows.Forms.Button();
            this.button_8 = new System.Windows.Forms.Button();
            this.button_9 = new System.Windows.Forms.Button();
            this.button_Multiplication = new System.Windows.Forms.Button();
            this.button_4 = new System.Windows.Forms.Button();
            this.button_5 = new System.Windows.Forms.Button();
            this.button_6 = new System.Windows.Forms.Button();
            this.button_Division = new System.Windows.Forms.Button();
            this.button_2 = new System.Windows.Forms.Button();
            this.button_3 = new System.Windows.Forms.Button();
            this.button_Minus = new System.Windows.Forms.Button();
            this.button_1 = new System.Windows.Forms.Button();
            this.button_0 = new System.Windows.Forms.Button();
            this.button_Point = new System.Windows.Forms.Button();
            this.button_Equal = new System.Windows.Forms.Button();
            this.button_Plus = new System.Windows.Forms.Button();
            this.button_delete = new System.Windows.Forms.Button();
            this.button_percent = new System.Windows.Forms.Button();
            this.button_square = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // calculatorDisplay
            // 
            this.calculatorDisplay.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.calculatorDisplay.Location = new System.Drawing.Point(-4, 0);
            this.calculatorDisplay.Name = "calculatorDisplay";
            this.calculatorDisplay.Size = new System.Drawing.Size(287, 160);
            this.calculatorDisplay.TabIndex = 1;
            this.calculatorDisplay.Text = "";
            // 
            // button_7
            // 
            this.button_7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button_7.Location = new System.Drawing.Point(-4, 212);
            this.button_7.Name = "button_7";
            this.button_7.Size = new System.Drawing.Size(75, 61);
            this.button_7.TabIndex = 2;
            this.button_7.Text = "7";
            this.button_7.UseVisualStyleBackColor = true;
            this.button_7.Click += new System.EventHandler(this.NumberButton_Click);
            // 
            // button_8
            // 
            this.button_8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button_8.Location = new System.Drawing.Point(68, 212);
            this.button_8.Name = "button_8";
            this.button_8.Size = new System.Drawing.Size(75, 61);
            this.button_8.TabIndex = 3;
            this.button_8.Text = "8";
            this.button_8.UseVisualStyleBackColor = true;
            this.button_8.Click += new System.EventHandler(this.NumberButton_Click);
            // 
            // button_9
            // 
            this.button_9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button_9.Location = new System.Drawing.Point(139, 212);
            this.button_9.Name = "button_9";
            this.button_9.Size = new System.Drawing.Size(75, 61);
            this.button_9.TabIndex = 4;
            this.button_9.Text = "9";
            this.button_9.UseVisualStyleBackColor = true;
            this.button_9.Click += new System.EventHandler(this.NumberButton_Click);
            // 
            // button_Multiplication
            // 
            this.button_Multiplication.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button_Multiplication.Location = new System.Drawing.Point(139, 155);
            this.button_Multiplication.Name = "button_Multiplication";
            this.button_Multiplication.Size = new System.Drawing.Size(75, 61);
            this.button_Multiplication.TabIndex = 5;
            this.button_Multiplication.Text = "X";
            this.button_Multiplication.UseVisualStyleBackColor = true;
            this.button_Multiplication.Click += new System.EventHandler(this.OperatorButton_Click);
            // 
            // button_4
            // 
            this.button_4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button_4.Location = new System.Drawing.Point(-4, 268);
            this.button_4.Name = "button_4";
            this.button_4.Size = new System.Drawing.Size(75, 61);
            this.button_4.TabIndex = 6;
            this.button_4.Text = "4";
            this.button_4.UseVisualStyleBackColor = true;
            this.button_4.Click += new System.EventHandler(this.NumberButton_Click);
            // 
            // button_5
            // 
            this.button_5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button_5.Location = new System.Drawing.Point(68, 268);
            this.button_5.Name = "button_5";
            this.button_5.Size = new System.Drawing.Size(75, 61);
            this.button_5.TabIndex = 7;
            this.button_5.Text = "5";
            this.button_5.UseVisualStyleBackColor = true;
            this.button_5.Click += new System.EventHandler(this.NumberButton_Click);
            // 
            // button_6
            // 
            this.button_6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button_6.Location = new System.Drawing.Point(139, 268);
            this.button_6.Name = "button_6";
            this.button_6.Size = new System.Drawing.Size(75, 61);
            this.button_6.TabIndex = 8;
            this.button_6.Text = "6";
            this.button_6.UseVisualStyleBackColor = true;
            this.button_6.Click += new System.EventHandler(this.NumberButton_Click);
            // 
            // button_Division
            // 
            this.button_Division.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button_Division.Location = new System.Drawing.Point(68, 155);
            this.button_Division.Name = "button_Division";
            this.button_Division.Size = new System.Drawing.Size(75, 61);
            this.button_Division.TabIndex = 9;
            this.button_Division.Text = "/";
            this.button_Division.UseVisualStyleBackColor = true;
            this.button_Division.Click += new System.EventHandler(this.OperatorButton_Click);
            // 
            // button_2
            // 
            this.button_2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button_2.Location = new System.Drawing.Point(68, 325);
            this.button_2.Name = "button_2";
            this.button_2.Size = new System.Drawing.Size(75, 61);
            this.button_2.TabIndex = 11;
            this.button_2.Text = "2";
            this.button_2.UseVisualStyleBackColor = true;
            this.button_2.Click += new System.EventHandler(this.NumberButton_Click);
            // 
            // button_3
            // 
            this.button_3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button_3.Location = new System.Drawing.Point(139, 325);
            this.button_3.Name = "button_3";
            this.button_3.Size = new System.Drawing.Size(75, 61);
            this.button_3.TabIndex = 12;
            this.button_3.Text = "3";
            this.button_3.UseVisualStyleBackColor = true;
            this.button_3.Click += new System.EventHandler(this.NumberButton_Click);
            // 
            // button_Minus
            // 
            this.button_Minus.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button_Minus.Location = new System.Drawing.Point(208, 155);
            this.button_Minus.Name = "button_Minus";
            this.button_Minus.Size = new System.Drawing.Size(75, 61);
            this.button_Minus.TabIndex = 13;
            this.button_Minus.Text = "-";
            this.button_Minus.UseVisualStyleBackColor = true;
            this.button_Minus.Click += new System.EventHandler(this.OperatorButton_Click_Minus);
            // 
            // button_1
            // 
            this.button_1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button_1.Location = new System.Drawing.Point(-4, 325);
            this.button_1.Name = "button_1";
            this.button_1.Size = new System.Drawing.Size(75, 61);
            this.button_1.TabIndex = 10;
            this.button_1.Text = "1";
            this.button_1.UseVisualStyleBackColor = true;
            this.button_1.Click += new System.EventHandler(this.NumberButton_Click);
            // 
            // button_0
            // 
            this.button_0.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button_0.Location = new System.Drawing.Point(68, 383);
            this.button_0.Name = "button_0";
            this.button_0.Size = new System.Drawing.Size(75, 61);
            this.button_0.TabIndex = 14;
            this.button_0.Text = "0";
            this.button_0.UseVisualStyleBackColor = true;
            this.button_0.Click += new System.EventHandler(this.NumberButton_Click);
            // 
            // button_Point
            // 
            this.button_Point.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button_Point.Location = new System.Drawing.Point(-4, 383);
            this.button_Point.Name = "button_Point";
            this.button_Point.Size = new System.Drawing.Size(75, 61);
            this.button_Point.TabIndex = 15;
            this.button_Point.Text = ".";
            this.button_Point.UseVisualStyleBackColor = true;
            this.button_Point.Click += new System.EventHandler(this.Button_Point_Click);
            // 
            // button_Equal
            // 
            this.button_Equal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button_Equal.Location = new System.Drawing.Point(208, 325);
            this.button_Equal.Name = "button_Equal";
            this.button_Equal.Size = new System.Drawing.Size(75, 119);
            this.button_Equal.TabIndex = 16;
            this.button_Equal.Text = "=";
            this.button_Equal.UseVisualStyleBackColor = true;
            this.button_Equal.Click += new System.EventHandler(this.Button_Equal_Click);
            // 
            // button_Plus
            // 
            this.button_Plus.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button_Plus.Location = new System.Drawing.Point(208, 212);
            this.button_Plus.Name = "button_Plus";
            this.button_Plus.Size = new System.Drawing.Size(75, 61);
            this.button_Plus.TabIndex = 17;
            this.button_Plus.Text = "+";
            this.button_Plus.UseVisualStyleBackColor = true;
            this.button_Plus.Click += new System.EventHandler(this.OperatorButton_Click);
            // 
            // button_delete
            // 
            this.button_delete.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button_delete.Location = new System.Drawing.Point(-4, 155);
            this.button_delete.Name = "button_delete";
            this.button_delete.Size = new System.Drawing.Size(75, 61);
            this.button_delete.TabIndex = 18;
            this.button_delete.Text = "DEL";
            this.button_delete.UseVisualStyleBackColor = true;
            this.button_delete.Click += new System.EventHandler(this.Button_Delete_Click);
            // 
            // button_percent
            // 
            this.button_percent.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button_percent.Location = new System.Drawing.Point(139, 383);
            this.button_percent.Name = "button_percent";
            this.button_percent.Size = new System.Drawing.Size(75, 61);
            this.button_percent.TabIndex = 19;
            this.button_percent.Text = "%";
            this.button_percent.UseVisualStyleBackColor = true;
            this.button_percent.Click += new System.EventHandler(this.Button_Percent_Click);
            // 
            // button_square
            // 
            this.button_square.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button_square.Location = new System.Drawing.Point(208, 268);
            this.button_square.Name = "button_square";
            this.button_square.Size = new System.Drawing.Size(75, 61);
            this.button_square.TabIndex = 20;
            this.button_square.Text = "x^2";
            this.button_square.UseVisualStyleBackColor = true;
            this.button_square.Click += new System.EventHandler(this.Button_Square_Click);
            // 
            // Calculator
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(281, 440);
            this.Controls.Add(this.button_Equal);
            this.Controls.Add(this.button_square);
            this.Controls.Add(this.button_percent);
            this.Controls.Add(this.button_delete);
            this.Controls.Add(this.button_Plus);
            this.Controls.Add(this.button_Point);
            this.Controls.Add(this.button_0);
            this.Controls.Add(this.button_Minus);
            this.Controls.Add(this.button_3);
            this.Controls.Add(this.button_2);
            this.Controls.Add(this.button_1);
            this.Controls.Add(this.button_Division);
            this.Controls.Add(this.button_6);
            this.Controls.Add(this.button_5);
            this.Controls.Add(this.button_4);
            this.Controls.Add(this.button_Multiplication);
            this.Controls.Add(this.button_9);
            this.Controls.Add(this.button_8);
            this.Controls.Add(this.button_7);
            this.Controls.Add(this.calculatorDisplay);
            this.Name = "Calculator";
            this.Text = "Calc";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.RichTextBox calculatorDisplay;
        private System.Windows.Forms.Button button_7;
        private System.Windows.Forms.Button button_8;
        private System.Windows.Forms.Button button_9;
        private System.Windows.Forms.Button button_Multiplication;
        private System.Windows.Forms.Button button_4;
        private System.Windows.Forms.Button button_5;
        private System.Windows.Forms.Button button_6;
        private System.Windows.Forms.Button button_Division;
        private System.Windows.Forms.Button button_2;
        private System.Windows.Forms.Button button_3;
        private System.Windows.Forms.Button button_Minus;
        private System.Windows.Forms.Button button_1;
        private System.Windows.Forms.Button button_0;
        private System.Windows.Forms.Button button_Point;
        private System.Windows.Forms.Button button_Equal;
        private System.Windows.Forms.Button button_Plus;
        private System.Windows.Forms.Button button_delete;
        private System.Windows.Forms.Button button_percent;
        private System.Windows.Forms.Button button_square;
    }
}