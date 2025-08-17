using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorApp.Commands
{
    class Calculator
    {
        public double Add(double a, double b) => a + b;
        public double Sub(double a, double b) => a - b;
        public double Mul(double a, double b) => a * b;
        public double Div(double a, double b) => b != 0 ? a / b : double.NaN;
        public double Sqr(double a) => a < 0 ? double.NaN : Math.Sqrt(a);
        public double Expon(double a, double b) => Math.Pow(a, b);
        public double LnX(double a) => Math.Log(a);

        public const double Pi = 3.14159265359;

        public const double e = 2.71828;
    }
}
