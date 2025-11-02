using ExpresionesAritmeticas;

namespace pregunta2.Tests;

public class ParserTests
{
    [Fact]
    public void ParsePrefix_SimpleNumber_ReturnsNumber()
    {
        var expr = Parser.ParsePrefix(new[] { "42" });
        Assert.IsType<Number>(expr);
        Assert.Equal(42, expr.Evaluate());
    }

    [Fact]
    public void ParsePrefix_SimpleAddition_ReturnsCorrectOperation()
    {
        var expr = Parser.ParsePrefix(new[] { "+", "3", "4" });
        Assert.IsType<BinaryOperation>(expr);
        Assert.Equal(7, expr.Evaluate());
    }

    [Fact]
    public void ParsePrefix_Example1FromSpec_ReturnsCorrectResult()
    {
        // + * + 3 4 5 7 = (3 + 4) * 5 + 7 = 42
        var expr = Parser.ParsePrefix(new[] { "+", "*", "+", "3", "4", "5", "7" });
        Assert.Equal(42, expr.Evaluate());
        Assert.Equal("(3 + 4) * 5 + 7", expr.ToInfix());
    }

    [Fact]
    public void ParsePrefix_EmptyExpression_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() => Parser.ParsePrefix(Array.Empty<string>()));
    }

    [Fact]
    public void ParsePrefix_InvalidToken_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() => Parser.ParsePrefix(new[] { "abc" }));
    }

    [Fact]
    public void ParsePrefix_ExtraTokens_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() => Parser.ParsePrefix(new[] { "+", "3", "4", "5" }));
    }

    [Fact]
    public void ParsePostfix_SimpleNumber_ReturnsNumber()
    {
        var expr = Parser.ParsePostfix(new[] { "42" });
        Assert.IsType<Number>(expr);
        Assert.Equal(42, expr.Evaluate());
    }

    [Fact]
    public void ParsePostfix_SimpleAddition_ReturnsCorrectOperation()
    {
        var expr = Parser.ParsePostfix(new[] { "3", "4", "+" });
        Assert.IsType<BinaryOperation>(expr);
        Assert.Equal(7, expr.Evaluate());
    }

    [Fact]
    public void ParsePostfix_Example2FromSpec_ReturnsCorrectResult()
    {
        // 8 3 - 8 4 4 + * + = 8 - 3 + 8 * (4 + 4) = 69
        var expr = Parser.ParsePostfix(new[] { "8", "3", "-", "8", "4", "4", "+", "*", "+" });
        Assert.Equal(69, expr.Evaluate());
        Assert.Equal("8 - 3 + 8 * (4 + 4)", expr.ToInfix());
    }

    [Fact]
    public void ParsePostfix_EmptyExpression_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() => Parser.ParsePostfix(Array.Empty<string>()));
    }

    [Fact]
    public void ParsePostfix_InsufficientOperands_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() => Parser.ParsePostfix(new[] { "3", "+" }));
    }

    [Fact]
    public void ParsePostfix_MalformedExpression_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() => Parser.ParsePostfix(new[] { "3", "4", "5", "+" }));
    }

    [Fact]
    public void ParsePostfix_InvalidToken_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() => Parser.ParsePostfix(new[] { "abc" }));
    }

    [Theory]
    [InlineData(new[] { "+", "10", "5" }, 15)]
    [InlineData(new[] { "-", "10", "5" }, 5)]
    [InlineData(new[] { "*", "10", "5" }, 50)]
    [InlineData(new[] { "/", "10", "5" }, 2)]
    public void ParsePrefix_AllOperators_WorkCorrectly(string[] tokens, int expected)
    {
        var expr = Parser.ParsePrefix(tokens);
        Assert.Equal(expected, expr.Evaluate());
    }

    [Theory]
    [InlineData(new[] { "10", "5", "+" }, 15)]
    [InlineData(new[] { "10", "5", "-" }, 5)]
    [InlineData(new[] { "10", "5", "*" }, 50)]
    [InlineData(new[] { "10", "5", "/" }, 2)]
    public void ParsePostfix_AllOperators_WorkCorrectly(string[] tokens, int expected)
    {
        var expr = Parser.ParsePostfix(tokens);
        Assert.Equal(expected, expr.Evaluate());
    }

    [Fact]
    public void ParsePrefix_NegativeNumbers_WorkCorrectly()
    {
        var expr = Parser.ParsePrefix(new[] { "+", "-5", "10" });
        Assert.Equal(5, expr.Evaluate());
    }

    [Fact]
    public void ParsePostfix_NegativeNumbers_WorkCorrectly()
    {
        var expr = Parser.ParsePostfix(new[] { "-5", "10", "+" });
        Assert.Equal(5, expr.Evaluate());
    }
}
