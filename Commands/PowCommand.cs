using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace CalculatorApp.Commands
{
    class PowCommand : ICalculatorCommand
    {
        Calculator calculator;
        double a;
        double b;

        public PowCommand(Calculator calculator, double a, double b)
        {
            this.calculator = calculator;
            this.a = a;
            this.b = b;
        }

        public double Execute()
        {
            return calculator.Expon(a, b);
        }

        public double Undo()
        {
            return a;
        }
    }
}
