using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace Pregunta4
{
    class Program
    {
        const int X = 6, Y = 0, Z = 5;
        const int ALPHA = 4;  // ((X + Y) % 5) + 3
        const int BETA = 3;   // ((Y + Z) % 5) + 3
        const int ALPHA_BETA = 12;  // ALPHA * BETA

        // (a) Direct recursive without optimization
        static long FDirectRecursive(int n)
        {
            if (n < ALPHA_BETA)
                return n;

            long result = 0;
            for (int i = 1; i <= ALPHA; i++)
            {
                result += FDirectRecursive(n - BETA * i);
            }

            return result;
        }

        // (b) Taail recursive with memoization
        static long FTailRecursive(int n)
        {
            var memo = new Dictionary<int, long>();
            return FTailRecursiveHelper(n, memo);
        }

        static long FTailRecursiveHelper(int n, Dictionary<int, long> memo)
        {
            if (n < ALPHA_BETA)
                return n;

            if (memo.ContainsKey(n))
                return memo[n];

            long result = FTailRecursiveCalculate(n, 1, 0, memo);
            memo[n] = result;
            return result;
        }

        static long FTailRecursiveCalculate(int n, int i, long accumulator, Dictionary<int, long> memo)
        {
            if (i > ALPHA)
                return accumulator;

            long term = FTailRecursiveHelper(n - BETA * i, memo);
            return FTailRecursiveCalculate(n, i + 1, accumulator + term, memo);
        }

        // (c) Iterative
        static long FIterative(int n)
        {
            var memo = new Dictionary<int, long>();

            for (int current = 0; current <= n; current++)
            {
                if (current < ALPHA_BETA)
                {
                    memo[current] = current;
                }
                else
                {
                    long sum = 0;
                    for (int i = 1; i <= ALPHA; i++)
                    {
                        sum += memo[current - BETA * i];
                    }
                    memo[current] = sum;
                }
            }

            return memo[n];
        }

        static (long result, double timeMs) MeasureTime(Func<int, long> function, int n, int repetitions = 1)
        {
            var times = new List<double>();
            long result = 0;

            for (int i = 0; i < repetitions; i++)
            {
                var sw = Stopwatch.StartNew();
                result = function(n);
                sw.Stop();
                times.Add(sw.Elapsed.TotalMilliseconds);
            }

            return (result, times.Average());
        }

        static void VerifyImplementations()
        {
            Console.WriteLine("=" + new string('=', 79));
            Console.WriteLine("VERIFICACIÓN DE IMPLEMENTACIONES");
            Console.WriteLine("=" + new string('=', 79));
            Console.WriteLine();

            var testValues = new[] { 0, 1, 5, 10, 11, 12, 13, 15, 18, 20 };

            Console.WriteLine($"{"n",4} {"Directa",12} {"Cola",12} {"Iterativa",12} {"Estado",10}");
            Console.WriteLine(new string('-', 80));

            bool allCorrect = true;
            foreach (var n in testValues)
            {
                var direct = FDirectRecursive(n);
                var tail = FTailRecursive(n);
                var iterative = FIterative(n);

                bool match = (direct == tail && tail == iterative);
                string status = match ? "✓" : "✗";

                Console.WriteLine($"{n,4} {direct,12} {tail,12} {iterative,12} {status,10}");

                if (!match)
                    allCorrect = false;
            }

            Console.WriteLine();
            Console.WriteLine(allCorrect 
                ? "✓ Todas las implementaciones son correctas" 
                : "✗ Hay diferencias");
            Console.WriteLine();
        }

        static void ComparativeAnalysis()
        {
            Console.WriteLine("=" + new string('=', 79));
            Console.WriteLine("ANÁLISIS COMPARATIVO DE RENDIMIENTO");
            Console.WriteLine("=" + new string('=', 79));
            Console.WriteLine();

            var results = new List<(int n, long result, double direct, double tail, double iterative)>();

            Console.WriteLine($"{"n",4} {"F(n)",15} {"Directa (ms)",15} {"Cola (ms)",12} {"Iterativa (ms)",15}");
            Console.WriteLine(new string('-', 80));

            for (int n = 40; n <= 80; n++)
            {
                try
                {
                    var (resDirect, timeDirect) = MeasureTime(FDirectRecursive, n, 3);
                    var (resTail, timeTail) = MeasureTime(FTailRecursive, n, 5);
                    var (resIterative, timeIterative) = MeasureTime(FIterative, n, 5);

                    Console.WriteLine($"{n,4} {resDirect,15} {timeDirect,15:F3} {timeTail,12:F3} {timeIterative,15:F3}");

                    results.Add((n, resDirect, timeDirect, timeTail, timeIterative));
                }
                catch (Exception e)
                {
                    Console.WriteLine($"{n,4} Error: {e.Message}");
                }
            }

            ExportToCSV(results);
        }

        static void ExportToCSV(List<(int n, long result, double direct, double tail, double iterative)> results)
        {
            using (var writer = new StreamWriter("resultados_analisis.csv"))
            {
                writer.WriteLine("n,resultado,tiempo_recursiva_directa_ms,tiempo_recursiva_cola_ms,tiempo_iterativa_ms");

                foreach (var r in results)
                {
                    writer.WriteLine($"{r.n},{r.result},{r.direct},{r.tail},{r.iterative}");
                }
            }

            Console.WriteLine();
            Console.WriteLine("✓ Datos exportados a: resultados_analisis.csv");
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            Console.WriteLine($"Constantes: X={X}, Y={Y}, Z={Z}");
            Console.WriteLine($"α={ALPHA}, β={BETA}, α×β={ALPHA_BETA}");
            Console.WriteLine();

            VerifyImplementations();
            ComparativeAnalysis();

            Console.WriteLine("Ejecuta 'python3 graficar.py' para generar gráficos.");
        }
    }
}
