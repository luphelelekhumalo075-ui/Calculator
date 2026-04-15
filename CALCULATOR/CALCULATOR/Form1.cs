using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CALCULATOR
{
    public partial class Form1 : Form
    {
        private double result = 0;
        private string currentOperation = "";
        private bool operationJustPerformed = false;

        public Form1()
        {
            InitializeComponent();
            textBox1.Text = "0";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button14_Click(object sender, EventArgs e)
        {
            CalculateResult();
            currentOperation = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AppendNumber("1");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AppendNumber("2");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AppendNumber("3");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AppendNumber("4");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            AppendNumber("5");
        }

        private void button6_Click(object sender, EventArgs e)
        {
            AppendNumber("6");
        }

        private void button7_Click(object sender, EventArgs e)
        {
            AppendNumber("7");
        }

        private void button8_Click(object sender, EventArgs e)
        {
            AppendNumber("8");
        }

        private void button9_Click(object sender, EventArgs e)
        {
            AppendNumber("9");
        }

        private void button10_Click(object sender, EventArgs e)
        {
            PerformOperation("+");
        }

        private void button11_Click(object sender, EventArgs e)
        {
            AppendNumber("0");
        }

        private void button12_Click(object sender, EventArgs e)
        {
            PerformOperation("*");
        }

        private void button13_Click(object sender, EventArgs e)
        {
            PerformOperation("-");
        }

        private void button15_Click(object sender, EventArgs e)
        {
            PerformOperation("/");
        }

        private void button16_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            result = 0;
            currentOperation = "";
            operationJustPerformed = false;
        }

        private void AppendNumber(string number)
        {
            
            if (textBox1.Text == "0" || operationJustPerformed)
            {
                textBox1.Clear();
                operationJustPerformed = false;
            }

            
            textBox1.Text += number;
        }

        private void PerformOperation(string op)
        {
            
            if (currentOperation != "" && !operationJustPerformed)
            {
                CalculateResult();
            }

            
            if (textBox1.Text != "")
            {
                result = double.Parse(textBox1.Text);
                currentOperation = op;
                operationJustPerformed = true;
            }
        }

        private void CalculateResult()
        {
            if (currentOperation != "" && !operationJustPerformed && textBox1.Text != "")
            {
                double secondNumber = double.Parse(textBox1.Text);

                switch (currentOperation)
                {
                    case "-":
                        textBox1.Text = (result - secondNumber).ToString();
                        break;
                    case "+":
                        textBox1.Text = (result + secondNumber).ToString();
                        break;
                    case "*":
                        textBox1.Text = (result * secondNumber).ToString();
                        break;
                    case "/":
                        if (secondNumber != 0)
                            textBox1.Text = (result / secondNumber).ToString();
                        else
                        {
                            textBox1.Text = "Cannot divide by zero";
                            result = 0;
                            currentOperation = "";
                            operationJustPerformed = true;
                            return;
                        }
                        break;
                }

                result = double.Parse(textBox1.Text);
                operationJustPerformed = true;
            }
        }

        private void button17_Click(object sender, EventArgs e)
        {
            Backspace();
        }

        private void Backspace()
        {
            if (operationJustPerformed)
                return;

            
            if (textBox1.Text.Length > 1)
            {
                
                textBox1.Text = textBox1.Text.Substring(0, textBox1.Text.Length - 1);
            }
            
            else if (textBox1.Text.Length == 1 ||
                    (textBox1.Text.Length == 2 && textBox1.Text.StartsWith("-")))
            {
                
                textBox1.Text = "0";
            }

           
            if (textBox1.Text == "-")
            {
                textBox1.Text = "0";
            }
        }

        private void button18_Click(object sender, EventArgs e)
        {
            AddDecimalPoint();
        }

        private void AddDecimalPoint()
        {         
            if (operationJustPerformed)
            {
                textBox1.Text = "0.";
                operationJustPerformed = false;
                return;
            }

            if (!textBox1.Text.Contains("."))
            {
                textBox1.Text += ".";
            }
        }
    }
}
