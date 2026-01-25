namespace ShapesProject.Calculator;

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