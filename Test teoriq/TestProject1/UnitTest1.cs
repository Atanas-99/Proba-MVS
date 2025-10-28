namespace TestProject1
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
            int year = 2024;
            bool result = IsLeapYear(year);
            Assert.IsTrue(result);
        }

        [Test]
        public void TestIfodinaNeEVisokosna()
        {
            int year = 2023;
            bool result = IsLeapYear(year);
            Assert.IsFalse(result);

           
        }
        public void TestIfGodinaEVisokosna()
        {
            int year = 2020;
            bool result = IsLeapYear(year);
            Assert.IsTrue(result);

          
        }
        public  void TestIfGodinaNeEVisokosna()
        {
            int year = 2021;
            bool result = IsLeapYear(year);
            Assert.IsFalse(result);

           
        }
    }
}