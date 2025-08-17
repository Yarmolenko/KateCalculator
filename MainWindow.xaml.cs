using CalculatorApp.Commands;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace CalculatorApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private double a;
        private double b;
        private string operation;
        private Calculator calculator;
        private CalculatorInvoker invoker;
        private ICalculatorCommand command;

        public MainWindow()
        {
            InitializeComponent();
            calculator = new Calculator();
            invoker = new CalculatorInvoker();
        }

        private double num;
        private void OnClickButton(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            string el = btn.Content.ToString();

            if(double.TryParse(el, out num) || el == "," || (el == "-" && string.IsNullOrEmpty(TextBox.Text)))
            {
                TextBox.Text += el;
            }
            else if ((el == "+" || el == "-" || el == "×" || el == "÷" || el == "√x" || el == "xⁿ" || el == "ln") && operation == null)
            {
                this.a = double.Parse(TextBox.Text);
                operation = el;
                TextBox.Text += el;
                textboxA.Text = TextBox.Text;
                TextBox.Text = "";
            }
            else if(el == "=")
            {
                if (operation != "√x" && operation != "ln")
                {
                    this.b = double.Parse(TextBox.Text);
                    textboxA.Text += b;
                }
                
                switch (operation)
                {
                    case "+": command = new AddCommand(calculator, a, b); break;
                    case "-": command = new SubCommand(calculator, a, b); break;
                    case "×": command = new MulCommand(calculator, a, b); break;
                    case "÷": command = new DivCommand(calculator, a, b); break;
                    case "√x": command = new SqrtCommand(calculator, a); break;
                    case "xⁿ": command = new PowCommand(calculator, a, b); break;
                    case "ln": command = new LnCommand(calculator, a); break;
                }
                
                TextBox.Text = invoker.SetCommand(command).ToString();
                operation = null;
            }

        }

        private void buttonArr_Click(object sender, RoutedEventArgs e)
        {
            if(TextBox.Text.Length > 0)
                TextBox.Text = TextBox.Text.Remove(TextBox.Text.Length - 1);
        }

        private void buttonC_Click(object sender, RoutedEventArgs e)
        {
            TextBox.Text = "";
        }

        private void buttonCE_Click(object sender, RoutedEventArgs e)
        {
            this.b = 0;
            TextBox.Text = "";
        }

        private void buttonExtra_Click(object sender, RoutedEventArgs e)
        {
            if (ExtraColumn.Width.Value == 0)
            {
                ExtraColumn.Width = new GridLength(1, GridUnitType.Star);
                this.Width += 108;
            }
            else
            {
                ExtraColumn.Width = new GridLength(0);
                this.Width -= 108;
            }
        }

        private void buttonPi_Click(object sender, RoutedEventArgs e)
        {
            TextBox.Text = Math.PI.ToString();
        }

        private void buttonE_Click(object sender, RoutedEventArgs e)
        {
            TextBox.Text = Math.E.ToString();
        }
    }
}  
