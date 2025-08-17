using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorApp.Commands
{
    class SqrtCommand : ICalculatorCommand
    {
        private Calculator calculator;
        double a;

        public SqrtCommand(Calculator calculator, double a)
        {
            this.calculator = calculator;
            this.a = a;
        }

        public double Execute()
        {
            return calculator.Sqr(a);
        }

        public double Undo()
        {
            return a;
        }
    }
}
