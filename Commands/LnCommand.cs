using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorApp.Commands
{
    class LnCommand : ICalculatorCommand
    {
        Calculator calculator;
        double a;

        public LnCommand(Calculator calculator, double a)
        {
            this.calculator = calculator;
            this.a = a;
        }

        public double Execute()
        {
            return calculator.LnX(a);
        }

        public double Undo()
        {
            return a;
        }
    }
}
