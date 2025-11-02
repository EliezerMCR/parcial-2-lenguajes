using ExpresionesAritmeticas;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("=== Evaluador de Expresiones Aritméticas ===");
        Console.WriteLine("Comandos disponibles:");
        Console.WriteLine("  EVAL <PRE|POST> <expresión>");
        Console.WriteLine("  MOSTRAR <PRE|POST> <expresión>");
        Console.WriteLine("  SALIR");
        Console.WriteLine();

        while (true)
        {
            Console.Write("> ");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                continue;

            try
            {
                if (!ProcessCommand(input.Trim()))
                    break;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine();
        }
    }

    public static bool ProcessCommand(string input)
    {
        string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 0)
            return true;

        string command = parts[0].ToUpper();

        switch (command)
        {
            case "SALIR":
                Console.WriteLine("Saliendo...");
                return false;

            case "EVAL":
                ProcessEval(parts);
                return true;

            case "MOSTRAR":
                ProcessMostrar(parts);
                return true;

            default:
                Console.WriteLine($"Comando desconocido: {command}");
                Console.WriteLine("Comandos válidos: EVAL, MOSTRAR, SALIR");
                return true;
        }
    }

    public static void ProcessEval(string[] parts)
    {
        if (parts.Length < 3)
        {
            Console.WriteLine("Uso: EVAL <PRE|POST> <expresión>");
            return;
        }

        string order = parts[1].ToUpper();
        string[] tokens = parts[2..];

        Expression expr = order switch
        {
            "PRE" => Parser.ParsePrefix(tokens),
            "POST" => Parser.ParsePostfix(tokens),
            _ => throw new ArgumentException($"Orden inválido: {order}. Use PRE o POST")
        };

        int result = expr.Evaluate();
        Console.WriteLine(result);
    }

    public static void ProcessMostrar(string[] parts)
    {
        if (parts.Length < 3)
        {
            Console.WriteLine("Uso: MOSTRAR <PRE|POST> <expresión>");
            return;
        }

        string order = parts[1].ToUpper();
        string[] tokens = parts[2..];

        Expression expr = order switch
        {
            "PRE" => Parser.ParsePrefix(tokens),
            "POST" => Parser.ParsePostfix(tokens),
            _ => throw new ArgumentException($"Orden inválido: {order}. Use PRE o POST")
        };

        string infix = expr.ToInfix();
        Console.WriteLine(infix);
    }
}
