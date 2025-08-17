using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorApp.Commands
{
    class AddCommand : ICalculatorCommand
    {
        private Calculator calculator;
        private double a;
        private double b;

        public AddCommand(Calculator calculator, double a, double b)
        {
            this.calculator = calculator;
            this.a = a;
            this.b = b;
        }

        public double Execute()
        {
            return calculator.Add(a, b);
        }

        public double Undo()
        {
            return a;
        }
    }
}
