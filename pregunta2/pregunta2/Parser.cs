namespace ExpresionesAritmeticas;

/// <summary>
/// Parser para expresiones en notación prefija y postfija
/// </summary>
public static class Parser
{
    /// <summary>
    /// Parsea una expresión en notación prefija
    /// </summary>
    public static Expression ParsePrefix(string[] tokens)
    {
        if (tokens.Length == 0)
            throw new ArgumentException("No hay tokens para parsear");

        int index = 0;
        Expression expression = ParsePrefixRecursive(tokens, ref index);

        if (index != tokens.Length)
            throw new ArgumentException("Expresión mal formada: tokens adicionales al final");

        return expression;
    }

    private static Expression ParsePrefixRecursive(string[] tokens, ref int index)
    {
        if (index >= tokens.Length)
            throw new ArgumentException("Expresión incompleta");

        string token = tokens[index++];

        // Si es un operador, parsear sus dos operandos
        if (IsOperator(token))
        {
            OperatorType operatorType = GetOperatorType(token);
            Expression left = ParsePrefixRecursive(tokens, ref index);
            Expression right = ParsePrefixRecursive(tokens, ref index);
            return new BinaryOperation(operatorType, left, right);
        }
        
        // Si es un número, retornarlo
        if (int.TryParse(token, out int value))
        {
            return new Number(value);
        }

        throw new ArgumentException($"Token inválido: {token}");
    }

    /// <summary>
    /// Parsea una expresión en notación postfija
    /// </summary>
    public static Expression ParsePostfix(string[] tokens)
    {
        if (tokens.Length == 0)
            throw new ArgumentException("No hay tokens para parsear");

        Stack<Expression> stack = new Stack<Expression>();

        foreach (string token in tokens)
        {
            if (IsOperator(token))
            {
                // Un operador necesita dos operandos
                if (stack.Count < 2)
                    throw new ArgumentException($"No hay suficientes operandos para el operador {token}");

                // En postfijo, el segundo elemento sacado es el operando izquierdo
                Expression right = stack.Pop();
                Expression left = stack.Pop();

                OperatorType operatorType = GetOperatorType(token);
                stack.Push(new BinaryOperation(operatorType, left, right));
            }
            else if (int.TryParse(token, out int value))
            {
                stack.Push(new Number(value));
            }
            else
            {
                throw new ArgumentException($"Token inválido: {token}");
            }
        }

        if (stack.Count != 1)
            throw new ArgumentException("Expresión mal formada");

        return stack.Pop();
    }

    /// <summary>
    /// Verifica si un token es un operador válido
    /// </summary>
    private static bool IsOperator(string token)
    {
        return token is "+" or "-" or "*" or "/";
    }

    /// <summary>
    /// Convierte un símbolo de operador a su tipo correspondiente
    /// </summary>
    private static OperatorType GetOperatorType(string token)
    {
        return token switch
        {
            "+" => OperatorType.Add,
            "-" => OperatorType.Subtract,
            "*" => OperatorType.Multiply,
            "/" => OperatorType.Divide,
            _ => throw new ArgumentException($"Operador desconocido: {token}")
        };
    }
}
