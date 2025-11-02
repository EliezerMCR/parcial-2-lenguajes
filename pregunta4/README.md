# Pregunta 4 – F<sub>α,β</sub>(n)

Implementaciones en C# de la función F<sub>α,β</sub>(n) con α=4 y β=3:
- Recursiva directa
- Recursiva de cola (con memoización)
- Iterativa

## Prerrequisitos
- .NET SDK 9.0
- Python 3 con `matplotlib` y `numpy`

## Ejecutar el análisis
```bash
dotnet run
```
Esto muestra la verificación de las tres versiones, mide tiempos para `n = 40..80` y crea `resultados_analisis.csv`.

## Generar gráficos
```bash
python graficar.py
```
Se producirán los archivos PNG con las comparaciones de rendimiento.
