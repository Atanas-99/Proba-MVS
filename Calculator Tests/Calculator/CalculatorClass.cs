using System;

namespace Calculator
{
   public class CalculatorClass
    {
        public double Substract(double number1, double number2)
        {
           return ( number1 - number2);
        }

       public double Sum(double number1, double number2)
        {
            return (number1 + number2);
        }
        public double Multipli(double number1, double number2)
        {
            return (number1 * number2);
        }
        public double Divide(double number1, double number2)
        {
            if (number2 == 0)
            {
                throw new DivideByZeroException("ne moje da sa deri na 0");
            }
            return (number1 / number2);
        }
        public double Power(double number1, double number2)
        {
            int result = 1;
            for (int i = 0; i < number1; i++)
            {
                result += (int)number1;
            }
            return (number1 * number2);
        }        
    }
}