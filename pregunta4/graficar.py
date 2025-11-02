from __future__ import annotations

import csv
from pathlib import Path
from typing import Dict, Iterable, List

import matplotlib.pyplot as plt
import numpy as np

BASE_DIR = Path(__file__).resolve().parent
CSV_PATH = BASE_DIR / "resultados_analisis.csv"


def read_csv_data(path: Path = CSV_PATH) -> List[Dict[str, float]]:
    with path.open(newline="", encoding="utf-8") as fh:
        reader = csv.DictReader(fh)
        return [
            {
                "n": int(row["n"]),
                "result": int(row["resultado"]),
                "direct": float(row["tiempo_recursiva_directa_ms"]),
                "tail": float(row["tiempo_recursiva_cola_ms"]),
                "iterative": float(row["tiempo_iterativa_ms"]),
            }
            for row in reader
        ]


def prepare_series(data: Iterable[Dict[str, float]]) -> Dict[str, np.ndarray]:
    data = list(data)
    n_values = np.fromiter((item["n"] for item in data), dtype=int)
    results = np.fromiter((item["result"] for item in data), dtype=int)
    direct_times = np.fromiter(
        (item["direct"] if item["direct"] > 0 else np.nan for item in data),
        dtype=float,
    )
    tail_times = np.fromiter((item["tail"] for item in data), dtype=float)
    iterative_times = np.fromiter((item["iterative"] for item in data), dtype=float)
    direct_mask = ~np.isnan(direct_times)

    return {
        "n": n_values,
        "result": results,
        "direct": direct_times,
        "tail": tail_times,
        "iterative": iterative_times,
        "direct_mask": direct_mask,
    }


def plot_time_series(
    n: np.ndarray,
    tail: np.ndarray,
    iterative: np.ndarray,
    direct: np.ndarray,
    direct_mask: np.ndarray,
    filename: str,
    title: str,
    include_direct: bool = True,
) -> None:
    fig, ax = plt.subplots(figsize=(12, 7))

    if include_direct and direct_mask.any():
        ax.plot(
            n[direct_mask],
            direct[direct_mask],
            "o-",
            linewidth=3,
            markersize=9,
            label="Recursiva directa",
            color="#e74c3c",
        )

    ax.plot(
        n,
        tail,
        "s-",
        linewidth=3,
        markersize=9,
        label="Recursiva de cola",
        color="#3498db",
    )
    ax.plot(
        n,
        iterative,
        "^-",
        linewidth=3,
        markersize=9,
        label="Iterativa",
        color="#2ecc71",
    )

    ax.set_xlabel("n", fontsize=14, fontweight="bold")
    ax.set_ylabel("Tiempo (ms)", fontsize=14, fontweight="bold")
    ax.set_title(title, fontsize=16, fontweight="bold", pad=18)
    ax.legend(fontsize=12, framealpha=0.95)
    ax.grid(True, alpha=0.35, linestyle="--")
    ax.set_xlim(n.min() - 1, n.max() + 1)

    fig.tight_layout()
    fig.savefig(BASE_DIR / filename, dpi=300, bbox_inches="tight")
    plt.close(fig)


def plot_growth(n: np.ndarray, result: np.ndarray) -> None:
    fig, ax = plt.subplots(figsize=(12, 7))
    ax.plot(n, result, "o-", linewidth=3, markersize=9, color="#9b59b6")
    ax.fill_between(n, result, alpha=0.3, color="#9b59b6")

    ax.set_xlabel("n", fontsize=14, fontweight="bold")
    ax.set_ylabel("F₄,₃(n)", fontsize=14, fontweight="bold")
    ax.set_title("Crecimiento de F₄,₃(n)", fontsize=16, fontweight="bold", pad=18)
    ax.grid(True, alpha=0.35, linestyle="--")

    ax.axvline(x=12, color="red", linestyle="--", linewidth=2, alpha=0.6)
    ax.text(
        12,
        result.max() * 0.45,
        "n = α×β = 12\n(inicio recursión)",
        fontsize=11,
        ha="left",
        va="center",
        bbox=dict(boxstyle="round,pad=0.5", facecolor="white", alpha=0.8),
    )
    ax.annotate(
        f"F({int(n.max())}) = {int(result.max())}",
        xy=(n.max(), result.max()),
        xytext=(n.max() - 5, result.max() * 0.75),
        arrowprops=dict(arrowstyle="->", linewidth=1.5),
        bbox=dict(boxstyle="round,pad=0.4", facecolor="yellow", alpha=0.7),
        fontsize=11,
    )

    fig.tight_layout()
    fig.savefig(BASE_DIR / "3_crecimiento_funcion.png", dpi=300, bbox_inches="tight")
    plt.close(fig)


def plot_speedup(
    n: np.ndarray,
    direct: np.ndarray,
    tail: np.ndarray,
    iterative: np.ndarray,
    direct_mask: np.ndarray,
) -> None:
    if not direct_mask.any():
        return

    fig, ax = plt.subplots(figsize=(12, 7))
    tail_speedup = direct[direct_mask] / tail[direct_mask]
    iterative_speedup = direct[direct_mask] / iterative[direct_mask]

    ax.plot(
        n[direct_mask],
        tail_speedup,
        "o-",
        linewidth=3,
        markersize=9,
        label="Cola vs directa",
        color="#3498db",
    )
    ax.plot(
        n[direct_mask],
        iterative_speedup,
        "s-",
        linewidth=3,
        markersize=9,
        label="Iterativa vs directa",
        color="#2ecc71",
    )

    ax.axhline(y=1.0, color="red", linestyle="--", linewidth=2, alpha=0.7)
    ax.set_xlabel("n", fontsize=14, fontweight="bold")
    ax.set_ylabel("Speedup (×)", fontsize=14, fontweight="bold")
    ax.set_title("Speedup respecto a la recursiva directa", fontsize=16, fontweight="bold")
    ax.legend(fontsize=12, framealpha=0.95)
    ax.grid(True, alpha=0.35, linestyle="--")

    fig.tight_layout()
    fig.savefig(BASE_DIR / "4_speedup.png", dpi=300, bbox_inches="tight")
    plt.close(fig)


def plot_boxplot(
    direct: np.ndarray,
    tail: np.ndarray,
    iterative: np.ndarray,
    direct_mask: np.ndarray,
) -> None:
    fig, ax = plt.subplots(figsize=(10, 7))
    series = []
    labels = []

    if direct_mask.any():
        series.append(direct[direct_mask])
        labels.append("Recursiva\ndirecta")

    series.append(tail)
    labels.append("Recursiva\nde cola")
    series.append(iterative)
    labels.append("Iterativa")

    box = ax.boxplot(
        series,
        tick_labels=labels,
        patch_artist=True,
        showmeans=True,
        meanline=True,
    )

    colors = ["#e74c3c", "#3498db", "#2ecc71"] if direct_mask.any() else ["#3498db", "#2ecc71"]
    for patch, color in zip(box["boxes"], colors):
        patch.set_facecolor(color)
        patch.set_alpha(0.7)

    ax.set_ylabel("Tiempo (ms)", fontsize=13, fontweight="bold")
    ax.set_title("Distribución de tiempos de ejecución", fontsize=16, fontweight="bold")
    ax.grid(True, axis="y", alpha=0.35, linestyle="--")

    fig.tight_layout()
    fig.savefig(BASE_DIR / "5_distribucion_tiempos.png", dpi=300, bbox_inches="tight")
    plt.close(fig)


def plot_table(data: List[Dict[str, float]]) -> None:
    fig, ax = plt.subplots(figsize=(12, 8))
    ax.axis("off")

    last_rows = data[-15:]
    rows = []
    for item in last_rows:
        direct_value = f"{item['direct']:.4f}" if item["direct"] > 0 else "—"
        rows.append([item["n"], item["result"], direct_value, f"{item['tail']:.4f}", f"{item['iterative']:.4f}"])

    column_labels = ["n", "F₄,₃(n)", "Directa (ms)", "Cola (ms)", "Iterativa (ms)"]
    table = ax.table(
        cellText=rows,
        colLabels=column_labels,
        cellLoc="center",
        loc="center",
        colWidths=[0.1, 0.15, 0.2, 0.25, 0.25],
    )
    table.auto_set_font_size(False)
    table.set_fontsize(11)
    table.scale(1, 1.8)

    for col in range(len(column_labels)):
        table[(0, col)].set_facecolor("#3498db")
        table[(0, col)].set_text_props(weight="bold", color="white")

    for row_index in range(1, len(rows) + 1):
        background = "#ecf0f1" if row_index % 2 == 0 else "white"
        for col_index in range(len(column_labels)):
            table[(row_index, col_index)].set_facecolor(background)

    ax.set_title("Tabla de resultados (últimos 15 valores)", fontsize=16, fontweight="bold", pad=18)

    fig.savefig(BASE_DIR / "6_tabla_resultados.png", dpi=300, bbox_inches="tight")
    plt.close(fig)


def print_summary(series: Dict[str, np.ndarray]) -> None:
    print("\n" + "=" * 80)
    print("RESUMEN ESTADÍSTICO")
    print("=" * 80)

    mask = series["direct_mask"]
    if mask.any():
        direct_avg = series["direct"][mask].mean()
        print(f"Recursiva directa  : {direct_avg:8.4f} ms (promedio)")

    tail_avg = series["tail"].mean()
    iterative_avg = series["iterative"].mean()
    print(f"Recursiva de cola  : {tail_avg:8.4f} ms (promedio)")
    print(f"Iterativa          : {iterative_avg:8.4f} ms (promedio)")

    n_min, n_max = int(series["n"].min()), int(series["n"].max())
    f_min, f_max = int(series["result"].min()), int(series["result"].max())
    print(f"\nRango n: {n_min} → {n_max}")
    print(f"Rango F(n): {f_min} → {f_max}")

    if mask.any():
        print(f"\nSpeedup medio (cola vs directa)    : {direct_avg / tail_avg:6.2f}×")
        print(f"Speedup medio (iterativa vs directa): {direct_avg / iterative_avg:6.2f}×")

    print("=" * 80 + "\n")


def main() -> None:
    plt.style.use("seaborn-v0_8-darkgrid")

    print("Cargando datos desde resultados_analisis.csv...")
    data = read_csv_data()
    series = prepare_series(data)

    print("Generando gráficos...")
    plot_time_series(
        series["n"],
        series["tail"],
        series["iterative"],
        series["direct"],
        series["direct_mask"],
        "1_comparacion_completa.png",
        "Comparación de tiempos de ejecución - F₄,₃(n)",
        include_direct=True,
    )
    plot_time_series(
        series["n"],
        series["tail"],
        series["iterative"],
        series["direct"],
        series["direct_mask"],
        "2_cola_vs_iterativa.png",
        "Detalle: recursiva de cola vs iterativa",
        include_direct=False,
    )
    plot_growth(series["n"], series["result"])
    plot_speedup(
        series["n"], series["direct"], series["tail"], series["iterative"], series["direct_mask"]
    )
    plot_boxplot(series["direct"], series["tail"], series["iterative"], series["direct_mask"])
    plot_table(data)

    print_summary(series)

    print("✓ Gráficos creados:")
    for index, name in enumerate(
        [
            "1_comparacion_completa.png",
            "2_cola_vs_iterativa.png",
            "3_crecimiento_funcion.png",
            "4_speedup.png",
            "5_distribucion_tiempos.png",
            "6_tabla_resultados.png",
        ],
        start=1,
    ):
        print(f"  {index}. {name}")


if __name__ == "__main__":
    main()
