using UnityEngine;

public class MiListaArrayIntercambio
{
    private string[] datos;
    private int cantidad;

    public MiListaArrayIntercambio(int capacidadInicial = 4)
    {
        datos = new string[capacidadInicial];
        cantidad = 0;
    }

    public int CantidadIntercambio()
    {
        return cantidad;
    }

    public string ObtenerIntercambio(int indice)
    {
        if (indice < 0 || indice >= cantidad) return null;
        return datos[indice];
    }

    public void AñadirIntercambio(string nuevoDato)
    {
        if (cantidad == datos.Length)
        {
            DuplicarCapacidadIntercambio();
        }
        datos[cantidad] = nuevoDato;
        cantidad++;
    }

    // === NUEVO MÉTODO SOLICITADO ===
    // Intercambia dos elementos en tiempo O(1) comprobando validez de índices
    public void Intercambiar(int indiceA, int indiceB)
    {
        // 1. Validamos que ambos índices estén dentro del rango real de elementos (0 hasta cantidad - 1)
        if (indiceA < 0 || indiceA >= cantidad || indiceB < 0 || indiceB >= cantidad)
        {
            return; // Si alguno no es válido, salimos sin hacer nada para evitar errores (IndexOutOfRange)
        }

        // 2. Intercambio directo usando una variable temporal (Coste O(1))
        string auxiliar = datos[indiceA];
        datos[indiceA] = datos[indiceB];
        datos[indiceB] = auxiliar;
    }

    private void DuplicarCapacidadIntercambio()
    {
        string[] nuevoArray = new string[datos.Length * 2];
        for (int i = 0; i < cantidad; i++)
        {
            nuevoArray[i] = datos[i];
        }
        datos = nuevoArray;
    }
}
