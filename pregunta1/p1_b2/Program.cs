/*
 * Pregunta 1.b.ii - Implementación de Mergesort en C#
 * 
 * EXPLICACIÓN DE DECISIONES DE IMPLEMENTACIÓN:
 * 
 * 1. DIVIDE Y CONQUISTA:
 *    Dividimos recursivamente el arreglo en mitades hasta tener subarreglos de 1 elemento,
 *    luego fusionamos los subarreglos ordenados.
 * 
 * 2. FUNCIÓN MERGE:
 *    Fusiona dos subarreglos ordenados usando un arreglo temporal.
 *    Compara elementos y copia el menor, manteniendo el orden.
 * 
 * 3. COMPLEJIDAD:
 *    - Tiempo: O(n log n)
 *    - Espacio: O(n)
 *    - Estable: mantiene orden relativo de elementos iguales
 */

using System;

class Program
{
    static void Merge(int[] arr, int left, int mid, int right)
    {
        int n1 = mid - left + 1;
        int n2 = right - mid;

        int[] leftArray = new int[n1];
        int[] rightArray = new int[n2];

        for (int i = 0; i < n1; i++)
            leftArray[i] = arr[left + i];
        
        for (int j = 0; j < n2; j++)
            rightArray[j] = arr[mid + 1 + j];

        int iIndex = 0, jIndex = 0, k = left;

        while (iIndex < n1 && jIndex < n2)
        {
            if (leftArray[iIndex] <= rightArray[jIndex])
            {
                arr[k] = leftArray[iIndex];
                iIndex++;
            }
            else
            {
                arr[k] = rightArray[jIndex];
                jIndex++;
            }
            k++;
        }

        while (iIndex < n1)
        {
            arr[k] = leftArray[iIndex];
            iIndex++;
            k++;
        }

        while (jIndex < n2)
        {
            arr[k] = rightArray[jIndex];
            jIndex++;
            k++;
        }
    }

    static void MergeSort(int[] arr, int left, int right)
    {
        if (left < right)
        {
            int mid = left + (right - left) / 2;

            MergeSort(arr, left, mid);
            MergeSort(arr, mid + 1, right);
            Merge(arr, left, mid, right);
        }
    }

    static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Uso: dotnet run <números separados por espacios>");
            Console.WriteLine("Ejemplo: dotnet run 38 27 43 3 9 82 10");
            return;
        }

        int[] arr = new int[args.Length];
        
        for (int i = 0; i < args.Length; i++)
        {
            if (!int.TryParse(args[i], out arr[i]))
            {
                Console.WriteLine($"Error: '{args[i]}' no es un número válido");
                return;
            }
        }

        // Caso especial: arreglo de un solo elemento ya está ordenado
        if (arr.Length == 1)
        {
            Console.WriteLine("Arreglo original: [" + string.Join(", ", arr) + "]");
            Console.WriteLine("Arreglo ordenado: [" + string.Join(", ", arr) + "]");
            return;
        }

        Console.WriteLine("Arreglo original: [" + string.Join(", ", arr) + "]");
        
        MergeSort(arr, 0, arr.Length - 1);
        
        Console.WriteLine("Arreglo ordenado: [" + string.Join(", ", arr) + "]");
    }
}
