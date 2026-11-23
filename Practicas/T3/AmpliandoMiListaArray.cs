using UnityEngine;

public class MiListaArray
{
    private string[] datos;
    private int cantidad;

    public MiListaArray(int capacidadInicial = 4)
    {
        datos = new string[capacidadInicial];
        cantidad = 0;
    }

    public int Cantidad()
    {
        return cantidad;
    }

    public string Obtener(int indice)
    {
        if (indice < 0 || indice >= cantidad) return null;
        return datos[indice];
    }

    public void Añadir(string nuevoDato)
    {
        if (cantidad == datos.Length)
        {
            DuplicarCapacidad();
        }
        datos[cantidad] = nuevoDato;
        cantidad++;
    }

    // === NUEVO MÉTODO SOLICITADO ===
    // Devuelve true si encuentra el elemento, o false si no está. Coste O(n).
    public bool Contiene(string itemBuscado)
    {
        // Recorremos desde 0 hasta 'cantidad' (los elementos reales de la lista)
        for (int i = 0; i < cantidad; i++)
        {
            // Comparamos el elemento guardado con el que buscamos
            if (datos[i] == itemBuscado)
            {
                return true; // ¡Encontrado!
            }
        }
        return false; // Recorrimos toda la lista y no está
    }

    // (El resto de métodos: InsertarEn, EliminarEn, DuplicarCapacidad se mantendrían igual...)
    // Insertar en una posición intermedia: Coste O(n) por desplazar elementos
    public void InsertarEn(int indice, string nuevoDato)
    {
        if (indice < 0 || indice > cantidad) return;

        if (cantidad == datos.Length)
        {
            DuplicarCapacidad();
        }

        // Desplazamos los elementos una casilla a la derecha para abrir hueco
        //Aqui recorremos el array al reves para asi olvidarnos de no pasarnos con el indice
        for (int i = cantidad; i > indice; i--)
        {
            datos[i] = datos[i - 1];
        }

        datos[indice] = nuevoDato;
        cantidad++;
    }

    // Eliminar de una posición intermedia: Coste O(n) por tapar el hueco
    public void EliminarEn(int indice)
    {
        if (indice < 0 || indice >= cantidad) return;

        // Desplazamos los elementos a la izquierda para tapar el hueco
        for (int i = indice; i < cantidad - 1; i++)
        {
            datos[i] = datos[i + 1];
        }

        cantidad--;
        datos[cantidad] = null; // Evitamos retener basura en memoria
    }
    private void DuplicarCapacidad()
    {
        string[] nuevoArray = new string[datos.Length * 2];
        for (int i = 0; i < cantidad; i++)
        {
            nuevoArray[i] = datos[i];
        }
        datos = nuevoArray;
    }
}
