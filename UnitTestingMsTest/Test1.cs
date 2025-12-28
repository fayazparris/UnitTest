using UnitTesting.Core.Features;

namespace UnitTesting.MsTest
{
    [TestClass]
    public sealed class CalculatorTests
    {
        [TestMethod]
        public void Add_TwoNumber_ReturnSum()
        {
            var calculator=new Calculator();
            int result=calculator.Add(2,3);
            Assert.AreEqual(5,result);
        }
    }
}
