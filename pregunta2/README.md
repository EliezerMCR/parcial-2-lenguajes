# Pregunta 2 - Evaluador de Expresiones Aritméticas

Programa en C# que maneja expresiones aritméticas sobre enteros en notaciones prefija y postfija.

## Estructura del Proyecto

```
pregunta2/
├── pregunta2/                      # Proyecto principal
│   ├── Expresion.cs               # Modelo de expresiones (Numero, OperacionBinaria)
│   ├── Parser.cs                  # Parser para notaciones prefija y postfija
│   ├── Program.cs                 # REPL interactivo
│   └── pregunta2.csproj
└── pregunta2.Tests/               # Proyecto de pruebas unitarias
    ├── ExpresionTests.cs          # Tests para el modelo de expresiones
    ├── ParserTests.cs             # Tests para los parsers
    └── pregunta2.Tests.csproj
```

## Características

### Operadores Soportados
- `+` : Suma
- `-` : Resta
- `*` : Multiplicación
- `/` : División entera

### Comandos Disponibles

#### 1. EVAL <orden> <expresión>
Evalúa una expresión y muestra su resultado numérico.

**Ejemplos:**
```bash
> EVAL PRE + * + 3 4 5 7
42

> EVAL POST 8 3 - 8 4 4 + * +
69
```

#### 2. MOSTRAR <orden> <expresión>
Convierte la expresión a notación infija con paréntesis mínimos.

**Ejemplos:**
```bash
> MOSTRAR PRE + * + 3 4 5 7
(3 + 4) * 5 + 7

> MOSTRAR POST 8 3 - 8 4 4 + * +
8 - 3 + 8 * (4 + 4)
```

#### 3. SALIR
Termina el programa.

## Uso

### Compilar y Ejecutar
```bash
cd pregunta2/pregunta2
dotnet run
```

### Ejemplos de Uso

```bash
=== Evaluador de Expresiones Aritméticas ===
Comandos disponibles:
  EVAL <PRE|POST> <expresión>
  MOSTRAR <PRE|POST> <expresión>
  SALIR

> EVAL PRE + 3 4
7

> MOSTRAR PRE * + 2 3 4
(2 + 3) * 4

> EVAL POST 10 5 -
5

> MOSTRAR POST 3 4 + 5 *
(3 + 4) * 5

> SALIR
Saliendo...
```

## Pruebas Unitarias

El proyecto incluye pruebas con xUnit en un proyecto separado (`pregunta2.Tests/`).

### Ejecutar Pruebas con Cobertura

```bash
cd pregunta2.Tests
dotnet test /p:CollectCoverage=true
```

### Ejecutar Solo Pruebas (sin cobertura)
```bash
cd pregunta2.Tests
dotnet test
```

## Requisitos
- .NET SDK 9.0
- **xUnit**: Framework de pruebas
- **coverlet.msbuild**: Herramienta adicional para cobertura se, instala usando `dotnet add package coverlet.msbuild`
