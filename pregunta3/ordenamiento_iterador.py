#!/usr/bin/env python3
"""
Pregunta 3c - Implementación de iterador de ordenamiento
"""

def ordenamiento_iterador(lista):
    """
    Iterador que devuelve elementos de la lista en orden sin pre-ordenarla.
    Usa selección iterativa: en cada paso encuentra y devuelve el mínimo.
    """
    # Crear una copia para no modificar la lista original
    elementos = lista.copy()
    
    while elementos:
        # Encontrar el mínimo elemento
        minimo = min(elementos)
        # Encontrar su índice
        indice = elementos.index(minimo)
        # Removerlo de la lista temporal
        elementos.pop(indice)
        # Devolver el mínimo
        yield minimo


# Pruebas
if __name__ == "__main__":
    print("=" * 60)
    print("Prueba del iterador de ordenamiento")
    print("=" * 60)
    
    # Caso del enunciado
    lista1 = [1, 3, 3, 2, 1]
    print(f"\nLista: {lista1}")
    print("Elementos en orden:")
    for x in ordenamiento_iterador(lista1):
        print(x, end=' ')
    
    # Más pruebas
    print("\n\n" + "=" * 60)
    print("Casos de prueba adicionales")
    print("=" * 60)
    
    test_cases = [
        [5, 2, 8, 1, 9],
        [3, 3, 3],
        [10],
        [5, 4, 3, 2, 1],
        [-5, 3, -1, 0, 2]
    ]
    
    for lista in test_cases:
        print(f"\nLista: {lista}")
        print("Ordenado: ", end='')
        for x in ordenamiento_iterador(lista):
            print(x, end=' ')
        print()
