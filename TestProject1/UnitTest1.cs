using NUnit.Framework;
using WinFormsApp1;

namespace Tests
{
    [TestFixture]
    public class CalculatorTests
    {
        Calculator calc = new Calculator();

        [Test]
        public void AddTest()
        {
            double result = calc.Calculate(5, 3, "+");
            Assert.AreEqual(8, result);
            Assert.That(expected == result);
        }

        [Test]
        public void SubtractTest()
        {
            double result = calc.Calculate(5, 3, "-");
            Assert.AreEqual(2, result);
        }

        [Test]
        public void MultiplyTest()
        {
            double result = calc.Calculate(5, 3, "*");
            Assert.AreEqual(15, result);
        }

        [Test]
        public void DivideTest()
        {
            double result = calc.Calculate(6, 3, "/");
            Assert.AreEqual(2, result);
        }

        [Test]
        public void PowerTest()
        {
            double result = calc.Calculate(2, 3, "^");
            Assert.AreEqual(8, result);
        }

        [Test]
        public void Grad1Test()
        {
            double result = calc.Calculate(1, 1, "grad(1)");
            Assert.AreEqual(45, result);
        }

        [Test]
        public void Grad2Test()
        {
            double result = calc.Calculate(1, 1, "grad(2)");
            Assert.AreEqual(45, result);
        }

        [Test]
        public void LengthTest()
        {
            double result = calc.Calculate(3, 4, "length");
            Assert.AreEqual(5, result);
        }
    }
}