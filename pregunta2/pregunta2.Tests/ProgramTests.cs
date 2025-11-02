using ExpresionesAritmeticas;

namespace pregunta2.Tests;

public class ProgramTests
{
    [Fact]
    public void ProcessCommand_UnknownCommand_PrintsErrorAndReturnsTrue()
    {
        // Redirigir la salida de consola para verificar el mensaje
        using var sw = new StringWriter();
        Console.SetOut(sw);

        var result = Program.ProcessCommand("UNKNOWN");

        Assert.True(result);
        Assert.Contains("Comando desconocido", sw.ToString());
    }

    [Fact]
    public void ProcessCommand_SalirCommand_ReturnsFalse()
    {
        using var sw = new StringWriter();
        var originalOut = Console.Out;
        try
        {
            Console.SetOut(sw);
            var result = Program.ProcessCommand("SALIR");
            Assert.False(result);
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    [Fact]
    public void ProcessCommand_EmptyInput_ReturnsTrue()
    {
        var result = Program.ProcessCommand("");
        Assert.True(result);
    }

    [Fact]
    public void ProcessCommand_WhitespaceOnly_ReturnsTrue()
    {
        var result = Program.ProcessCommand("   ");
        Assert.True(result);
    }

    [Fact]
    public void ProcessEval_MissingArguments_PrintsError()
    {
        using var sw = new StringWriter();
        Console.SetOut(sw);

        Program.ProcessEval(new[] { "EVAL" });

        Assert.Contains("Uso: EVAL <PRE|POST> <expresión>", sw.ToString());
    }

    [Fact]
    public void ProcessEval_OnlyOneArgument_PrintsError()
    {
        using var sw = new StringWriter();
        Console.SetOut(sw);

        Program.ProcessEval(new[] { "EVAL", "PRE" });

        Assert.Contains("Uso: EVAL <PRE|POST> <expresión>", sw.ToString());
    }

    [Fact]
    public void ProcessEval_InvalidOrder_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            Program.ProcessEval(new[] { "EVAL", "INFIX", "+", "3", "4" }));
    }

    [Fact]
    public void ProcessEval_ValidPrefixExpression_PrintsResult()
    {
        using var sw = new StringWriter();
        Console.SetOut(sw);

        Program.ProcessEval(new[] { "EVAL", "PRE", "+", "3", "4" });

        var output = sw.ToString().Trim();
        Assert.Equal("7", output);
    }

    [Fact]
    public void ProcessEval_ValidPostfixExpression_PrintsResult()
    {
        using var sw = new StringWriter();
        Console.SetOut(sw);

        Program.ProcessEval(new[] { "EVAL", "POST", "3", "4", "+" });

        var output = sw.ToString().Trim();
        Assert.Equal("7", output);
    }

    [Fact]
    public void ProcessEval_InvalidExpression_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            Program.ProcessEval(new[] { "EVAL", "PRE", "abc" }));
    }

    [Fact]
    public void ProcessMostrar_MissingArguments_PrintsError()
    {
        using var sw = new StringWriter();
        Console.SetOut(sw);

        Program.ProcessMostrar(new[] { "MOSTRAR" });

        Assert.Contains("Uso: MOSTRAR <PRE|POST> <expresión>", sw.ToString());
    }

    [Fact]
    public void ProcessMostrar_OnlyOneArgument_PrintsError()
    {
        using var sw = new StringWriter();
        Console.SetOut(sw);

        Program.ProcessMostrar(new[] { "MOSTRAR", "PRE" });

        Assert.Contains("Uso: MOSTRAR <PRE|POST> <expresión>", sw.ToString());
    }

    [Fact]
    public void ProcessMostrar_InvalidOrder_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            Program.ProcessMostrar(new[] { "MOSTRAR", "INFIX", "+", "3", "4" }));
    }

    [Fact]
    public void ProcessMostrar_ValidPrefixExpression_PrintsInfix()
    {
        using var sw = new StringWriter();
        Console.SetOut(sw);

        Program.ProcessMostrar(new[] { "MOSTRAR", "PRE", "+", "3", "4" });

        var output = sw.ToString().Trim();
        Assert.Equal("3 + 4", output);
    }

    [Fact]
    public void ProcessMostrar_ValidPostfixExpression_PrintsInfix()
    {
        using var sw = new StringWriter();
        Console.SetOut(sw);

        Program.ProcessMostrar(new[] { "MOSTRAR", "POST", "3", "4", "+" });

        var output = sw.ToString().Trim();
        Assert.Equal("3 + 4", output);
    }

    [Fact]
    public void ProcessMostrar_InvalidExpression_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            Program.ProcessMostrar(new[] { "MOSTRAR", "POST", "abc" }));
    }

    [Fact]
    public void ProcessCommand_CaseInsensitive_WorksCorrectly()
    {
        using var sw = new StringWriter();
        var originalOut = Console.Out;
        try
        {
            Console.SetOut(sw);
            var result = Program.ProcessCommand("salir");
            Assert.False(result);
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    [Fact]
    public void ProcessEval_DivisionByZero_ThrowsException()
    {
        Assert.Throws<DivideByZeroException>(() =>
            Program.ProcessEval(new[] { "EVAL", "PRE", "/", "10", "0" }));
    }

    [Fact]
    public void ProcessMostrar_ComplexExpression_PrintsCorrectInfix()
    {
        using var sw = new StringWriter();
        Console.SetOut(sw);

        // + * + 3 4 5 7 = (3 + 4) * 5 + 7
        Program.ProcessMostrar(new[] { "MOSTRAR", "PRE", "+", "*", "+", "3", "4", "5", "7" });

        var output = sw.ToString().Trim();
        Assert.Equal("(3 + 4) * 5 + 7", output);
    }

    [Fact]
    public void ProcessEval_ComplexExpression_CalculatesCorrectly()
    {
        using var sw = new StringWriter();
        Console.SetOut(sw);

        // 8 3 - 8 4 4 + * + = 8 - 3 + 8 * (4 + 4) = 69
        Program.ProcessEval(new[] { "EVAL", "POST", "8", "3", "-", "8", "4", "4", "+", "*", "+" });

        var output = sw.ToString().Trim();
        Assert.Equal("69", output);
    }
}

