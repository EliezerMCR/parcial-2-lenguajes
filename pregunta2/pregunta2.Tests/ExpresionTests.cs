using ExpresionesAritmeticas;

namespace pregunta2.Tests;

public class ExpressionTests
{
    [Fact]
    public void Number_Evaluate_ReturnsCorrectValue()
    {
        var num = new Number(42);
        Assert.Equal(42, num.Evaluate());
    }

    [Fact]
    public void Number_ToInfix_ReturnsCorrectString()
    {
        var num = new Number(42);
        Assert.Equal("42", num.ToInfix());
    }

    [Fact]
    public void Add_Evaluate_ReturnsCorrectSum()
    {
        var expr = new BinaryOperation(
            OperatorType.Add,
            new Number(5),
            new Number(3)
        );
        Assert.Equal(8, expr.Evaluate());
    }

    [Fact]
    public void Subtract_Evaluate_ReturnsCorrectDifference()
    {
        var expr = new BinaryOperation(
            OperatorType.Subtract,
            new Number(10),
            new Number(3)
        );
        Assert.Equal(7, expr.Evaluate());
    }

    [Fact]
    public void Multiply_Evaluate_ReturnsCorrectProduct()
    {
        var expr = new BinaryOperation(
            OperatorType.Multiply,
            new Number(6),
            new Number(7)
        );
        Assert.Equal(42, expr.Evaluate());
    }

    [Fact]
    public void Divide_Evaluate_ReturnsCorrectQuotient()
    {
        var expr = new BinaryOperation(
            OperatorType.Divide,
            new Number(20),
            new Number(4)
        );
        Assert.Equal(5, expr.Evaluate());
    }

    [Fact]
    public void ComplexExpression_Evaluate_ReturnsCorrectResult()
    {
        // (3 + 4) * 5 + 7 = 42
        var expr = new BinaryOperation(
            OperatorType.Add,
            new BinaryOperation(
                OperatorType.Multiply,
                new BinaryOperation(
                    OperatorType.Add,
                    new Number(3),
                    new Number(4)
                ),
                new Number(5)
            ),
            new Number(7)
        );
        Assert.Equal(42, expr.Evaluate());
    }

    [Fact]
    public void Add_ToInfix_FormatWithoutParenthesis()
    {
        var expr = new BinaryOperation(
            OperatorType.Add,
            new Number(3),
            new Number(4)
        );
        Assert.Equal("3 + 4", expr.ToInfix());
    }

    [Fact]
    public void Multiply_WithAdd_AddsParenthesis()
    {
        // (3 + 4) * 5
        var expr = new BinaryOperation(
            OperatorType.Multiply,
            new BinaryOperation(
                OperatorType.Add,
                new Number(3),
                new Number(4)
            ),
            new Number(5)
        );
        Assert.Equal("(3 + 4) * 5", expr.ToInfix());
    }

    [Fact]
    public void Subtract_Associativity_ParenthesisOnRight()
    {
        // 10 - (5 - 2)
        var expr = new BinaryOperation(
            OperatorType.Subtract,
            new Number(10),
            new BinaryOperation(
                OperatorType.Subtract,
                new Number(5),
                new Number(2)
            )
        );
        Assert.Equal("10 - (5 - 2)", expr.ToInfix());
    }

    [Fact]
    public void Divide_Associativity_ParenthesisOnRight()
    {
        // 20 / (4 / 2)
        var expr = new BinaryOperation(
            OperatorType.Divide,
            new Number(20),
            new BinaryOperation(
                OperatorType.Divide,
                new Number(4),
                new Number(2)
            )
        );
        Assert.Equal("20 / (4 / 2)", expr.ToInfix());
    }
}
