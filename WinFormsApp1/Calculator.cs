using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1
{
    public class Calculator
    {
        public double Calculate(double first, double second, string action)
        {
            switch (action)
            {
                case "+": return first + second;
                case "-": return first - second;
                case "*": return first * second;
                case "/":
                    if (second == 0)
                        throw new DivideByZeroException();
                    return first / second; 
                case "^": return Math.Pow(first, second);
                case "grad(1)": return Math.Atan(second / first) * (180 / Math.PI);
                case "grad(2)": return Math.Atan(first / second) * (180 / Math.PI);
                case "length": return Math.Sqrt(Math.Pow(first, 2) + Math.Pow(second, 2));
                default: throw new ArgumentException("Unknown operation");
            }
        }
    }
}
