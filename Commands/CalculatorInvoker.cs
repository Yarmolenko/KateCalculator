using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorApp.Commands
{
    class CalculatorInvoker
    {
        Stack<ICalculatorCommand> history = new Stack<ICalculatorCommand>();
        
        public double SetCommand(ICalculatorCommand command)
        {
            history.Push(command);
            return command.Execute();
        }
    }
}
