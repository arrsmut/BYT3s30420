using NUnit.Framework;

namespace ShapesProject.Tests;

public class CalculatorTests
{
    [Test]
    public void Addition_Works()
    {
        var calc = new Calculator.Calculator(5, 3, '+');
        Assert.That(calc.Calculate(), Is.EqualTo(8));
    }

    [Test]
    public void Subtraction_Works()
    {
        var calc = new Calculator.Calculator(10, 4, '-');
        Assert.That(calc.Calculate(), Is.EqualTo(6));
    }

    [Test]
    public void Multiplication_Works()
    {
        var calc = new Calculator.Calculator(6, 7, '*');
        Assert.That(calc.Calculate(), Is.EqualTo(42));
    }

    [Test]
    public void Division_Works()
    {
        var calc = new Calculator.Calculator(20, 5, '/');
        Assert.That(calc.Calculate(), Is.EqualTo(4));
    }

    [Test]
    public void Division_ByZero_Throws()
    {
        var calc = new Calculator.Calculator(10, 0, '/');
        Assert.Throws<DivideByZeroException>(() => calc.Calculate());
    }

    [Test]
    public void InvalidOperator_Throws()
    {
        var calc = new Calculator.Calculator(5, 5, '%');
        Assert.Throws<InvalidOperationException>(() => calc.Calculate());
    }
    
    [Test]
    public void Addition_WithNegativeNumbers_Works()
    {
        var calc = new Calculator.Calculator( -5, -3, '+');
        Assert.That(calc.Calculate(), Is.EqualTo(-8));
    }

    [Test]
    public void Subtraction_ResultIsNegative()
    {
        var calc = new Calculator.Calculator(3, 10, '-');
        Assert.That(calc.Calculate(), Is.EqualTo(-7));
    }

    [Test]
    public void Multiplication_ByZero_ReturnsZero()
    {
        var calc = new Calculator.Calculator(7, 0, '*');
        Assert.That(calc.Calculate(), Is.EqualTo(0));
    }

    [Test]
    public void Division_ResultIsDecimal()
    {
        var calc = new Calculator.Calculator(1, 4, '/');
        Assert.That(calc.Calculate(), Is.EqualTo(0.25).Within(0.001));
    }

}