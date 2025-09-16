using MainApp;

namespace TestProject
{
    [TestClass]
    public sealed class CalculatorTest
    {
        [TestMethod]
        public void TestAddWithPositiveArgs()
        {
            Calculator c = new Calculator(12, 15);

            int expectedResult = 27;

            int actualResult = c.Add();

            Assert.AreEqual(expectedResult, actualResult);
        }

        [TestMethod]
        public void TestAddWithNegativeArgs()
        {
            Calculator c = new Calculator(-12, -15);

            int expectedResult = -27;

            int actualResult = c.Add();

            Assert.AreEqual(expectedResult, actualResult);
        }
    }
}
