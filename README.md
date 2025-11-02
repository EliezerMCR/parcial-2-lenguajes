# Parcial 2 – Lenguajes

Universidad Simón Bolívar — CI3641 (Lenguajes de Programación I)  
Autor: Eliezer Cario (18-10605)

Repositorio con las respuestas a la tarea 2. Cada carpeta aborda una de las cuatro preguntas descritas en el enunciado.

## Requisitos iniciales
```bash
mise install
```

Instala `dotnet 9` y `python` definidos en `mise.toml`.

## Vista rápida del repositorio
```
parcial-2-lenguajes/
├── README.md                  ← este resumen
├── pregunta1/
│   ├── p1_a.md                ← teoría sobre C#
│   ├── p1_b1/ (count Collatz en C#)
│   └── p1_b2/ (Mergesort en C#)
├── pregunta2/
│   ├── pregunta2/             ← REPL que evalúa/convierte expresiones
│   └── pregunta2.Tests/       ← pruebas xUnit + cobertura
├── pregunta3/
│   ├── p3.md                  ← análisis de iteradores
│   ├── ordenamiento_iterador.py
└── pregunta4/
    ├── Pregunta4.cs           ← F recursiva/cola/iterativa
    ├── resultados_analisis.csv
    └── graficar.py + gráficos PNG
```

## Ejecuciones rápidas
- **Pregunta 1**  
  ```bash
  cd pregunta1/p1_b1
  dotnet run 42
  ```
  ```bash
  cd ../p1_b2
  dotnet run 38 27 43 3 9 82 10
  ```

- **Pregunta 2**  
  ```bash
  cd pregunta2/pregunta2
  dotnet run
  ```
  ```bash
  cd ../pregunta2.Tests
  dotnet test
  ```

- **Pregunta 3**  
  Consulta `p3.md` y, si quiere replicar las pruebas:
  ```bash
  cd pregunta3
  python ordenamiento_iterador.py
  ```

- **Pregunta 4**  
  ```bash
  cd pregunta4
  dotnet run
  python graficar.py   # para generar gráficos
  ```
