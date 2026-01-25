using ShapesProject.Calculator;

namespace ShapesProject;

internal class Program
{
    static void Main()
    {
        var calc = new Calculator.Calculator(10, 5, '+');
        Console.WriteLine(calc.Calculate());
    }
}