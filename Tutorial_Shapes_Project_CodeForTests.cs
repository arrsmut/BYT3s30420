using Tut2_s20123;
using NUnit.Framework;

namespace Tut2_s20123_Tests
{
    public class Tests
    {
        private readonly IShape sphere = new Sphere(5);
        private readonly IShape cube = new Cube(4);
        private readonly IShape cylinder = new Cylinder(3, 7);
        private readonly IShape rectangle = new Rectangle(4, 8);

        [Test]
        public void TestSphereCalculateArea()
        {
            Assert.That(sphere.CalculateArea(), Is.EqualTo(314.159).Within(0.001));
        }

        [Test]
        public void TestSphereCalculateVolume()
        {
            Assert.That(sphere.CalculateVolume(), Is.EqualTo(523.598).Within(0.001));
        }

        [Test]
        public void TestCubeCalculateArea()
        {
            Assert.That(cube.CalculateArea(), Is.EqualTo(96.000).Within(0.001));
        }

        [Test]
        public void TestCubeCalculateVolume()
        {
            Assert.That(cube.CalculateVolume(), Is.EqualTo(64.000).Within(0.001));
        }

        [Test]
        public void TestCylinderCalculateArea()
        {
            Assert.That(cylinder.CalculateArea(), Is.EqualTo(188.496).Within(0.001));
        }

        [Test]
        public void TestCylinderCalculateVolume()
        {
            Assert.That(cylinder.CalculateVolume(), Is.EqualTo(197.920).Within(0.001));
        }

        [Test]
        public void TestRectangleCalculateArea()
        {
            Assert.That(rectangle.CalculateArea(), Is.EqualTo(32.000).Within(0.001));
        }

        [Test]
        public void TestRectangleCalculateVolume()
        {
            Assert.That(rectangle.CalculateVolume(), Is.EqualTo(0.000).Within(0.001));
        }
    }
}

namespace Tut2_s20123
{
    public class Calculator
    {
        private readonly double a;
        private readonly double b;
        private readonly char op;

        public Calculator(double a, double b, char op)
        {
            this.a = a;
            this.b = b;
            this.op = op;
        }

        public double Calculate()
        {
            return op switch
            {
                '+' => a + b,
                '-' => a - b,
                '*' => a * b,
                '/' => b != 0 ? a / b : throw new DivideByZeroException(),
                _ => throw new InvalidOperationException("Invalid operator")
            };
        }
    }
}

namespace Tut2_s20123_Tests
{
    public class CalculatorTests
    {
        [Test]
        public void TestAddition()
        {
            var calc = new Tut2_s20123.Calculator(5, 3, '+');
            Assert.That(calc.Calculate(), Is.EqualTo(8));
        }

        [Test]
        public void TestSubtraction()
        {
            var calc = new Tut2_s20123.Calculator(10, 4, '-');
            Assert.That(calc.Calculate(), Is.EqualTo(6));
        }

        [Test]
        public void TestMultiplication()
        {
            var calc = new Tut2_s20123.Calculator(6, 7, '*');
            Assert.That(calc.Calculate(), Is.EqualTo(42));
        }

        [Test]
        public void TestDivision()
        {
            var calc = new Tut2_s20123.Calculator(20, 5, '/');
            Assert.That(calc.Calculate(), Is.EqualTo(4));
        }

        [Test]
        public void TestDivisionByZero()
        {
            var calc = new Tut2_s20123.Calculator(10, 0, '/');
            Assert.Throws<DivideByZeroException>(() => calc.Calculate());
        }

        [Test]
        public void TestInvalidOperator()
        {
            var calc = new Tut2_s20123.Calculator(5, 5, '%');
            Assert.Throws<InvalidOperationException>(() => calc.Calculate());
        }
    }
}
