using Calculator;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MS_test_Calculator
{
    [TestClass]
    public class UnitTest1
    {
        CalculatorClass myCalc = new CalculatorClass();
        [TestMethod]
        public void TestifSumPosNumWorkWithPosNumbers()
        {

            //Arange
            double number1 = 4;
            double number2 = 2.5;

         //   CalculatorClass myCalc = new CalculatorClass();
            //Act

            double result = myCalc.Sum(number1, number2);

            //Assert

            Assert.AreEqual(6.5, result,"Ne stawa brato");



        }
        [TestMethod]
        public void TestifSumPosNumWorkWithNegativeNumbers()
        {

            //Arange
            double number1 = -10;
            double number2 = -2.5;

            CalculatorClass myCalc = new CalculatorClass();
            //Act

            double result = myCalc.Sum(number1, number2);

            //Assert

            Assert.AreEqual(-12.5, result, "Ne stawa brato");
        }
        [TestMethod]
        public void TestifSumPosNumWorkWith1ZeroNumbers()
        {

            //Arange
            double number1 = 4;
            double number2 = 0;

            CalculatorClass myCalc = new CalculatorClass();
            //Act

            double result = myCalc.Sum(number1, number2);

            //Assert

            Assert.AreEqual(4, result, "Ne stawa brato");
        }
            [TestMethod]
        public void TestifPosNumWorkWithDividePosnumbers()
        {

            //Arange
            double number1 = 5;
            double number2 = 2;

            CalculatorClass myCalc = new CalculatorClass();
            //Act

            double result = myCalc.Divide(number1, number2);

            //Assert

            Assert.AreEqual(2.5, result, "Ne stawa brato");
        }

}
}
