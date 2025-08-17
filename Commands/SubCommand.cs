using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorApp.Commands
{
    class SubCommand : ICalculatorCommand
    {
        Calculator calculator;
        double a;
        double b;

        public SubCommand(Calculator calculator, double a, double b)
        {
            this.calculator = calculator;
            this.a = a;
            this.b = b;
        }

        public double Execute()
        {
            return calculator.Sub(a, b);
        }

        public double Undo()
        {
            return a;
        }
    }
}
