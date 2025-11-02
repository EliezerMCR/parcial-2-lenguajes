using System;

class Program
{
    // Función f(n) según la definición del problema
    static int F(int n)
    {
        if (n % 2 == 0)
        {
            return n / 2;
        }
        else
        {
            return 3 * n + 1;
        }
    }

    // Función count(n) que calcula cuántas aplicaciones de f se necesitan hasta llegar a 1
    static int Count(int n)
    {
        int contador = 0;
        
        while (n != 1)
        {
            n = F(n);
            contador++;
        }
        
        return contador;
    }

    static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Uso: dotnet run <número>");
            Console.WriteLine("Ejemplo: dotnet run 42");
            return;
        }

        if (!int.TryParse(args[0], out int n))
        {
            Console.WriteLine("Error: ingrese un número entero válido");
            return;
        }

        if (n <= 0)
        {
            Console.WriteLine("Error: el número debe ser positivo (mayor que 0)");
            return;
        }

        if (n == 1)
        {
            Console.WriteLine("count(1) = 0");
            return;
        }

        int resultado = Count(n);
        Console.WriteLine($"count({n}) = {resultado}");
    }
}
