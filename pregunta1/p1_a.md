# Pregunta 1.a — Lenguaje elegido: C#

## a) Descripción breve
C# es un lenguaje de alto nivel y propósito general, estáticamente tipado, multiparadigma (OO y rasgos funcionales), con recolección de basura. Se compila a IL y ejecuta en el CLR del ecosistema .NET. Ofrece una biblioteca estándar amplia, LINQ y soporte de asincronía con async/await.

## i) Estructuras de control de flujo
- Selección: `if`, `else if`, `else`, `switch` (con pattern matching), operador ternario `?:`
- Iteración: `for`, `foreach`, `while`, `do { } while`, con `break` y `continue`
- Transferencia: `return`, `goto`
- Iteradores: `yield return`, `yield break`
- Excepciones/recursos: `try`, `catch`, `finally`, `throw`, `using`/`await using`
- Asincronía: `async`, `await`

## ii) Orden de evaluación de expresiones y funciones
- Estrategia: **aplicativa (eager/strict)**; no es perezosa por defecto
- Argumentos/operandos: **izquierda → derecha**
- Cortocircuito: `&&`, `||`, `?:`, `??`, `?.` evalúan de izq→der y omiten el derecho si el izquierdo determina el resultado


## Observaciones personales
- C# utiliza el estilo Allman para las llaves (apertura en nueva línea), a diferencia de otros lenguajes como Java o JavaScript que usan llave de apertura en la misma línea. Aunque es la convención estándar, personalmente no me gustó esto :/
- Me gustó la historia de por qué el # del nombre.