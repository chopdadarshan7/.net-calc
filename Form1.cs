using System;
using System.Windows.Forms;

namespace CalculatorApp
{
    public partial class Form1 : Form
    {
        private double firstNumber = 0;
        private string operation = "";
        private bool isNewNumber = true;

        public Form1()
        {
            InitializeComponent();
        }

        private void NumberButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string number = btn.Tag.ToString();

            if (isNewNumber)
            {
                txtDisplay.Text = number;
                isNewNumber = false;
            }
            else
            {
                txtDisplay.Text += number;
            }
        }

        private void OperationButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            operation = btn.Tag.ToString();
            firstNumber = double.Parse(txtDisplay.Text);
            isNewNumber = true;
        }

        private void EqualsButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(operation))
                return;

            double secondNumber = double.Parse(txtDisplay.Text);
            double result = 0;

            try
            {
                switch (operation)
                {
                    case "+":
                        result = firstNumber + secondNumber;
                        break;
                    case "-":
                        result = firstNumber - secondNumber;
                        break;
                    case "*":
                        result = firstNumber * secondNumber;
                        break;
                    case "/":
                        if (secondNumber == 0)
                        {
                            MessageBox.Show("Error: Division by zero!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            ClearAll();
                            return;
                        }
                        result = firstNumber / secondNumber;
                        break;
                }

                txtDisplay.Text = result.ToString();
                isNewNumber = true;
                operation = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Calculation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ClearAll();
            }
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void ClearAll()
        {
            txtDisplay.Text = "0";
            firstNumber = 0;
            operation = "";
            isNewNumber = true;
        }

        private void DecimalButton_Click(object sender, EventArgs e)
        {
            if (isNewNumber)
            {
                txtDisplay.Text = "0.";
                isNewNumber = false;
            }
            else if (!txtDisplay.Text.Contains("."))
            {
                txtDisplay.Text += ".";
            }
        }

        private void TxtDisplay_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) 
                && e.KeyChar != '.' 
                && e.KeyChar != '+' 
                && e.KeyChar != '-' 
                && e.KeyChar != '*' 
                && e.KeyChar != '/' 
                && e.KeyChar != (char)Keys.Enter 
                && e.KeyChar != (char)Keys.Back 
                && e.KeyChar != (char)Keys.Escape)
            {
                e.Handled = true;
            }

            switch (e.KeyChar)
            {
                case (char)Keys.Enter:
                    EqualsButton_Click(sender, e);
                    break;
                case (char)Keys.Back:
                    if (txtDisplay.Text.Length > 0)
                        txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1);
                    break;
                case (char)Keys.Escape:
                    ClearButton_Click(sender, e);
                    break;
                case '0':
                case '1':
                case '2':
                case '3':
                case '4':
                case '5':
                case '6':
                case '7':
                case '8':
                case '9':
                case '.':
                    if (char.IsDigit(e.KeyChar))
                    {
                        Button tempBtn = new Button();
                        tempBtn.Tag = e.KeyChar.ToString();
                        NumberButton_Click(tempBtn, e);
                    }
                    else if (e.KeyChar == '.')
                    {
                        DecimalButton_Click(null, e);
                    }
                    break;
                case '+':
                case '-':
                case '*':
                case '/':
                    Button opBtn = new Button();
                    opBtn.Tag = e.KeyChar.ToString();
                    OperationButton_Click(opBtn, e);
                    break;
            }
        }
    }
}
