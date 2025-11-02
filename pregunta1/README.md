# Pregunta 1 - Lenguaje C#

## Estructura

```
pregunta1/
├── p1_a.md              # Parte (a): Descripción del lenguaje C#
├── p1_b1/               # Parte (b.i): Programa count(n)
│   ├── Program.cs
│   └── p1_b1.csproj
└── p1_b2/               # Parte (b.ii): Programa Mergesort
    ├── Program.cs
    └── p1_b2.csproj
```

## Parte (a) - Descripción del lenguaje

Ver archivo `p1_a.md` para la descripción completa de C# incluyendo:
- Características del lenguaje
- Estructuras de control de flujo
- Orden de evaluación de expresiones

## Parte (b) - Programas

### b.i - Función count(n)

Implementa la función de Collatz:
- `f(n) = n/2` si n es par
- `f(n) = 3n + 1` si n es impar

La función `count(n)` calcula cuántas aplicaciones consecutivas de `f` son necesarias hasta llegar a 1.

**Validaciones:**
- El número debe ser un entero válido
- El número debe ser positivo (n > 0)
- Caso especial: count(1) = 0

**Uso:**
```bash
cd p1_b1
dotnet run <número>
```

**Ejemplos:**
```bash
$ dotnet run 42
count(42) = 8

$ dotnet run 1
count(1) = 0

$ dotnet run 0
Error: el número debe ser positivo (mayor que 0)

$ dotnet run -5
Error: el número debe ser positivo (mayor que 0)
```

### b.ii - Mergesort

Implementación del algoritmo Mergesort.

**Características:**
- Complejidad: O(n log n)
- Divide y conquista
- Algoritmo estable
- Espacio adicional: O(n)
- Soporta números negativos y duplicados

**Validaciones:**
- Todos los argumentos deben ser números enteros válidos
- Funciona con arreglos de cualquier tamaño (incluyendo 1 elemento)

**Uso:**
```bash
cd p1_b2
dotnet run <números separados por espacios>
```

## Requisitos
- .NET SDK 9.0 
- El proyecto usa mise para gestión de herramientas
