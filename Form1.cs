using System;
using System.Windows.Forms;

namespace ComplexCalculator
{
    public partial class Form1 : Form
    {
        double result = 0;
        string operation = "";
        bool isNewEntry = false; 

        public Form1()
        {
            InitializeComponent();

            button5.Click += button_Click;   // 7
            button6.Click += button_Click;   // 8
            button7.Click += button_Click;   // 9
            button9.Click += button_Click;   // 4
            button10.Click += button_Click;  // 5
            button11.Click += button_Click;  // 6
            button13.Click += button_Click;  // 1
            button14.Click += button_Click;  // 2
            button15.Click += button_Click;  // 3
            button18.Click += button_Click;  // 0
            button17.Click += button_Click;  // .

            button8.Click += operator_Click;   // +
            button12.Click += operator_Click;  // -
            button16.Click += operator_Click;  // x
            button20.Click += operator_Click;  // /
            button4.Click += operator_Click;   // %

            button1.Click += buttonCE_Click;   // ce
            button2.Click += buttonC_Click;    // c
            button3.Click += buttonSqrt_Click; // sqrt
            button19.Click += button19_Click;  // =
        }

        private void button_Click(object? sender, EventArgs e)
        {
            if ((richTextBox1.Text == "0") || isNewEntry)
                richTextBox1.Clear();

            isNewEntry = false;
            Button button = (Button)sender!;

            if (button.Text == ".")
            {
                if (!richTextBox1.Text.Contains("."))
                    richTextBox1.Text += button.Text;
            }
            else
            {
                richTextBox1.Text += button.Text;
            }
        }

        private void operator_Click(object? sender, EventArgs e)
        {
            Button button = (Button)sender!;

            if (result != 0)
            {
                button19.PerformClick();
                operation = button.Text;
                isNewEntry = true;
            }
            else
            {
                operation = button.Text;
                if (double.TryParse(richTextBox1.Text, out result))
                {
                    isNewEntry = true;
                }
                else
                {
                    MessageBox.Show("Yanlış ədəd daxil edilib");
                }
            }
        }

        private void buttonCE_Click(object? sender, EventArgs e)
        {
            richTextBox1.Text = "0";
        }

        private void buttonC_Click(object? sender, EventArgs e)
        {
            richTextBox1.Text = "0";
            result = 0;
            operation = "";
        }

        private void button19_Click(object? sender, EventArgs e)
        {
            if (!double.TryParse(richTextBox1.Text, out double secondNumber))
            {
                MessageBox.Show("Yanlış ədəd daxil edilib");
                return;
            }

            switch (operation)
            {
                case "+":
                    richTextBox1.Text = (result + secondNumber).ToString();
                    break;
                case "-":
                    richTextBox1.Text = (result - secondNumber).ToString();
                    break;
                case "x":
                    richTextBox1.Text = (result * secondNumber).ToString();
                    break;
                case "/":
                    if (secondNumber == 0)
                        MessageBox.Show("0-a bölme yoxdur");
                    else
                        richTextBox1.Text = (result / secondNumber).ToString();
                    break;
                case "%":
                    richTextBox1.Text = (result % secondNumber).ToString();
                    break;
            }

            result = double.Parse(richTextBox1.Text);
            operation = "";
        }

        private void buttonSqrt_Click(object? sender, EventArgs e)
        {
            if (double.TryParse(richTextBox1.Text, out double value))
            {
                if (value < 0)
                    MessageBox.Show("Menfi ədədin kvadrat kökü yoxdur");
                else
                    richTextBox1.Text = Math.Sqrt(value).ToString();
            }
            else
            {
                MessageBox.Show("Yanlış ədəd daxil edilib");
            }
        }
    }
}
