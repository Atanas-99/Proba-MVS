using Изпитване_14._10;
namespace TestProject1
{ 
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
           
        }

        [TestCase (1)]
        [TestCase(33)]
        [TestCase ( 456)]
        [TestCase(12)]
        public void IfNumIsPositive(int num)
        {
            PosNegNum chislo = new PosNegNum();
            bool result = chislo.IsPositive(num);
            Assert.AreEqual(result, true);

        }


        [TestCase(-1)]
        [TestCase(-33)]
        [TestCase(-456)]
        [TestCase(-12)]
        public void IfNumIsNegative(int num)
        {
            PosNegNum chislo = new PosNegNum();
            bool result = chislo.IsPositive(num);
            Assert.AreEqual(result, false);

        }
    }
}