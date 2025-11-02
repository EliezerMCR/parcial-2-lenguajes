namespace ExpresionesAritmeticas;

/// <summary>
/// Clase base abstracta para representar expresiones aritméticas
/// </summary>
public abstract class Expression
{
    /// <summary>
    /// Evalúa la expresión y retorna su valor numérico
    /// </summary>
    public abstract int Evaluate();

    /// <summary>
    /// Convierte la expresión a notación infija con paréntesis mínimos
    /// </summary>
    public abstract string ToInfix();
    
    /// <summary>
    /// Obtiene la precedencia del operador (usado para minimizar paréntesis)
    /// </summary>
    public abstract int Precedence();
}

/// <summary>
/// Representa un número literal
/// </summary>
public class Number : Expression
{
    public int Value { get; }

    public Number(int value)
    {
        Value = value;
    }

    public override int Evaluate() => Value;

    public override string ToInfix() => Value.ToString();

    public override int Precedence() => int.MaxValue; // Máxima precedencia
}

/// <summary>
/// Tipos de operadores binarios soportados
/// </summary>
public enum OperatorType
{
    Add,
    Subtract,
    Multiply,
    Divide
}

/// <summary>
/// Representa una operación binaria (con dos operandos)
/// </summary>
public class BinaryOperation : Expression
{
    public OperatorType Operator { get; }
    public Expression Left { get; }
    public Expression Right { get; }

    public BinaryOperation(OperatorType operatorType, Expression left, Expression right)
    {
        Operator = operatorType;
        Left = left;
        Right = right;
    }

    public override int Evaluate()
    {
        int leftValue = Left.Evaluate();
        int rightValue = Right.Evaluate();

        return Operator switch
        {
            OperatorType.Add => leftValue + rightValue,
            OperatorType.Subtract => leftValue - rightValue,
            OperatorType.Multiply => leftValue * rightValue,
            OperatorType.Divide => leftValue / rightValue,
            _ => throw new InvalidOperationException($"Unknown operator: {Operator}")
        };
    }

    public override string ToInfix()
    {
        string symbol = Operator switch
        {
            OperatorType.Add => "+",
            OperatorType.Subtract => "-",
            OperatorType.Multiply => "*",
            OperatorType.Divide => "/",
            _ => "?"
        };

        string leftStr = Left.ToInfix();
        string rightStr = Right.ToInfix();

        // Determinar si necesitamos paréntesis
        bool needsLeftParenthesis = NeedsParenthesis(Left, true);
        bool needsRightParenthesis = NeedsParenthesis(Right, false);

        if (needsLeftParenthesis)
            leftStr = $"({leftStr})";
        
        if (needsRightParenthesis)
            rightStr = $"({rightStr})";

        return $"{leftStr} {symbol} {rightStr}";
    }

    /// <summary>
    /// Determina si un hijo necesita paréntesis basado en precedencia y asociatividad
    /// </summary>
    private bool NeedsParenthesis(Expression child, bool isLeft)
    {
        if (child is not BinaryOperation)
            return false;

        int parentPrecedence = Precedence();
        int childPrecedence = child.Precedence();

        // Si el hijo tiene menor precedencia, necesita paréntesis
        if (childPrecedence < parentPrecedence)
            return true;

        // Si tienen la misma precedencia y es hijo derecho, necesita paréntesis
        // (porque todos los operadores asocian a izquierda)
        if (childPrecedence == parentPrecedence && !isLeft)
        {
            // Para resta y división, el hijo derecho necesita paréntesis
            if (Operator == OperatorType.Subtract || Operator == OperatorType.Divide)
                return true;
        }

        return false;
    }

    public override int Precedence()
    {
        return Operator switch
        {
            OperatorType.Add => 1,
            OperatorType.Subtract => 1,
            OperatorType.Multiply => 2,
            OperatorType.Divide => 2,
            _ => 0
        };
    }
}
