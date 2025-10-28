using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Въведи число 1: ");
            double number1 = double.Parse(Console.ReadLine());
            Console.Write("Въведи число 2: ");
            double number2 = double.Parse(Console.ReadLine());
            CalculatorClass myCalc = new CalculatorClass();
            myCalc.Sum(number1, number2);
            double result = myCalc.Sum(number1, number2);           
            Console.WriteLine($"{number1} + {number2} = {result} ");
            result = myCalc.Substract(number1, number2);
            Console.WriteLine($"{number1} - {number2} = {result} ");
            result = myCalc.Multipli(number1, number2);
            Console.WriteLine($"{number1} * {number2} = {result} ");
            result = myCalc.Divide(number1, number2);
            Console.WriteLine($"{number1} / {number2} = {result} ");    
        }
    }
}
