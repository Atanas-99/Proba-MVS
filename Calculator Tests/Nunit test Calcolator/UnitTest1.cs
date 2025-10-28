namespace Nunit_test_Calcolator
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }
        [TestCase(20,-2)]
       // [Test]
        public void DivideTestWithPositiveNum(double number1, double number2)
        {
            CalculatorClass myCalc = new CalculatorClass();
            double result = myCalc.Divide(number1, number2);
             Assert.AreEqual(number1, result);
        }
    }
}