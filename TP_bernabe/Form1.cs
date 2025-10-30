using CalculatorPrivateAssembly;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CalculatorPrivateAssembly;

namespace TP_bernabe
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                float num1 = float.Parse(textBox1.Text);
                float num2 = float.Parse(textBox2.Text);
                string operation = comboBox1.SelectedItem.ToString();
                float result = 0;

                switch (operation)
                {
                    case "+":
                        result = BasicCalculator.Add(num1, num2);
                        break;
                    case "-":
                        result = BasicCalculator.Subtract(num1, num2);
                        break;
                    case "*":
                        result = BasicCalculator.Multiply(num1, num2);
                        break;
                    case "/":
                        result = BasicCalculator.Divide(num1, num2);
                        break;
                    default:
                        MessageBox.Show("Please select a valid operation.");
                        return;
                }

                label3.Text = result.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
