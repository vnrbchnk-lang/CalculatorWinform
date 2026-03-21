using NUnit.Framework;
using WinFormsApp1;

namespace CalcTests
{
    [TestFixture]
    public class CalculatorTests
    {
        private Calculator calc = new Calculator();

        [Test]
        public void AddTest()
        {
            double result = calc.Calculate(5, 2, "+");
            Assert.That(result, Is.EqualTo(7));
        }

        [Test]
        public void SubtractTest()
        {
            double result = calc.Calculate(5, 3, "-");
            Assert.That(result, Is.EqualTo(2));
        }

        [Test]
        public void MultiplyTest()
        {
            double result = calc.Calculate(5, 3, "*");
            Assert.That(result, Is.EqualTo(15));
        }

        [Test]
        public void DivideTest()
        {
            double result = calc.Calculate(6, 3, "/");
            Assert.That(result, Is.EqualTo(2));
        }

        [Test]
        public void PowerTest()
        {
            double result = calc.Calculate(2, 3, "^");
            Assert.That(result, Is.EqualTo(8));
        }

        [Test]
        public void Grad1Test()
        {
            double result = calc.Calculate(1, 1, "grad(1)");
            Assert.That(result, Is.EqualTo(45));
        }

        [Test]
        public void Grad2Test()
        {
            double result = calc.Calculate(1, 1, "grad(2)");
            Assert.That(result, Is.EqualTo(45));
        }

        [Test]
        public void LengthTest()
        {
            double result = calc.Calculate(3, 4, "length");
            Assert.That(result, Is.EqualTo(5));
        }

        [Test]
        public void DivideByZeroTest()
        {
            Assert.Throws<DivideByZeroException>(() => calc.Calculate(5, 0, "/"));
        }

        [Test]
        public void UnknownOperationTest()
        {
            Assert.Throws<ArgumentException>(() => calc.Calculate(1, 1, "o"));
        }
    }
}
