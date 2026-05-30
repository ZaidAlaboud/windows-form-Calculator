using System.Runtime.Intrinsics.X86;

namespace calc
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        double num1, num2, outcome;
        string operation;


        private void button1_Click(object sender, EventArgs e)
        {
            operationBox.Text += "1";

        }

        private void button2_Click(object sender, EventArgs e)
        {
            operationBox.Text += "2";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            operationBox.Text += "3";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            operationBox.Text += "4";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            operationBox.Text += "5";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            operationBox.Text += "6";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            operationBox.Text += "7";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            operationBox.Text += "8";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            operationBox.Text += "9";
        }

        private void button0_Click(object sender, EventArgs e)
        {
            operationBox.Text += "0";
        }
        private void button10_Click(object sender, EventArgs e)
        {
            operationBox.Text += ".";
        }

        private void buttonplus_Click(object sender, EventArgs e)
        {
            if (outcomeBox.Text != "")
            {
                operationBox.Text = outcomeBox.Text;
                operationBox.Text += "+";
                outcomeBox.Text = "";
            }
            else
            {
                operationBox.Text += "+";
            }
            operation = "+";


        }

        private void buttonminus_Click(object sender, EventArgs e)
        {
            if (outcomeBox.Text != "")
            {
                Convert.ToDouble(outcomeBox.Text);
                operationBox.Text = outcomeBox.Text;
                operationBox.Text += "-";
                outcomeBox.Text = "";
            }
            else
            {
                operationBox.Text += "-";
            }
            operation = "-";
        }

        private void buttonx_Click(object sender, EventArgs e)
        {
            if (outcomeBox.Text != "")
            {
                operationBox.Text = outcomeBox.Text;
                operationBox.Text += "x";
                outcomeBox.Text = "";
            }
            else
            {
                operationBox.Text += "x";
            }
            operation = "x";
        }

        private void buttony_Click(object sender, EventArgs e)
        {
            if (outcomeBox.Text != "")
            {
                operationBox.Text = outcomeBox.Text;
                operationBox.Text += "÷";
                outcomeBox.Text = "";
            }
            else
            {
                operationBox.Text += "÷";
            }
            operation = "÷";
        }

        private void buttonequal_Click(object sender, EventArgs e)
        {
            if (operation == "+")
            {
                string[] parts = operationBox.Text.Split('+');
                num1 = Convert.ToDouble(parts[0]);
                num2 = Convert.ToDouble(parts[1]);
            }
            else if (operation == "-")
            {
                string[] parts = operationBox.Text.Split('-');
                if (parts[0] == "")
                {
                    num1 = Convert.ToDouble("-" + parts[1]);
                    num2 = Convert.ToDouble(parts[2]);
                }
                else
                {
                    num1 = Convert.ToDouble(parts[0]);
                    num2 = Convert.ToDouble(parts[1]);
                }
            }
            else if (operation == "x")
            {
                string[] parts = operationBox.Text.Split('x');
                num1 = Convert.ToDouble(parts[0]);
                num2 = Convert.ToDouble(parts[1]);
            }
            else if (operation == "÷")
            {
                string[] parts = operationBox.Text.Split('÷');
                num1 = Convert.ToDouble(parts[0]);
                num2 = Convert.ToDouble(parts[1]);
            }

            if (operation == "+")
            {
                outcome = num1 + num2;
            }
            else if (operation == "-")
            {
                outcome = num1 - num2;
            }
            else if (operation == "x")
            {
                outcome = num1 * num2;
            }
            else if (operation == "÷")
            {
                outcome = num1 / num2;
            }

            outcomeBox.Text = outcome.ToString();

        }

        private void buttonclear_Click(object sender, EventArgs e)
        {
            operation = "";
            num1 = 0;
            num2 = 0;
            operationBox.Text = "";
            outcomeBox.Text = "";

        }

        private void buttondel_Click(object sender, EventArgs e)
        {
            string del = operationBox.Text;
            outcomeBox.Text = "";


            if (del != "")
            {
                operationBox.Text = del.Remove(del.Length - 1);
            }

        }

        
    }
}
