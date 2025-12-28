using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnitTesting.Core.Features;

namespace UnitTesting.MSTest
{
    [TestClass]
    public sealed class NumberHelperTests
    {
        private NumberHelper _numberHelper;
        [TestInitialize]
        public void Setup()
        {
            _numberHelper = new NumberHelper();
        }
        [TestCleanup]
        public void Cleanup()
        {
            _numberHelper = null;
        }
        [TestMethod]
        public void IsEven_GivenEvenNumber_ReturnsTrue()
        {
            
            
            int evenNumber = 4;
            
            bool result = _numberHelper.IsEven(evenNumber);
            
            Assert.IsTrue(result);
        }
        [TestMethod]
        public void IsEven_GivenOddNumber_ReturnsFalse()
        {
         
           
            int oddNumber = 5;
            // Act
            bool result = _numberHelper.IsEven(oddNumber);
            // Assert
            Assert.IsFalse(result);
        }
        [TestMethod]
        [DataRow(6,true)]
        [DataRow(4,true)]
        public void IsEven_GivenNumber_ReturnsExpectedResult(int number, bool expectedResult)
        {
            // Act
            bool result = _numberHelper.IsEven(number);
            // Assert
            Assert.AreEqual(expectedResult, result);
        }

    }
}
