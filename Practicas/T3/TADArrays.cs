using UnityEngine;

//1. Especificación y TAD Cargador de Munición: Diseña y programa la clase CargadorTAD respetando la encapsulación (variables private y métodos public).
//Debe almacenar hasta un máximo fijo de N balas usando un array e incluir las rutinas de acceso Disparar(), RecargarUnaBala(), RecargarCompleto() y BalasRestantes().
public class CargadorTAD
{
    // === ENCAPSULACIÓN ===
    //Las variables de almacenamiento físico son private para evitar accesos indebidos desde otros scripts.
    private int[] arrayBalas;
    private int cantidadActual;
    private int capacidadMaxima;

    //Contructor: inicializa el cargador con una capacidad máxima N y lo deja lleno por defecto.
    public CargadorTAD(int capacidadN)
    {
        capacidadMaxima = capacidadN;
        arrayBalas = new int[capacidadMaxima];
        cantidadActual = capacidadMaxima;

        for (int i = 0; i < capacidadMaxima; i++)
        {
            arrayBalas[i] = 1;
        }
    }

    // === MÉTODOS DE ACCESO ===
    // (Métodos auxiliares de consulta)
    public bool EstaVacia()
    {
        return cantidadActual == 0;
    }

    public bool EstaLlena()
    {
        return cantidadActual == capacidadMaxima;
    }

    public int BalasRestantes()
    {
        return cantidadActual;
    }

    // (Métodos de acceso)
    public bool Disparar()
    {
        if (EstaVacia())
        {
            return false;
        }

        cantidadActual--;
        arrayBalas[cantidadActual] = 0;
        return true;
    }

    public bool RecargarUnaBala()
    {
        if (EstaLlena())
        {
            return false; // El cargador ya está al máximo
        }

        arrayBalas[cantidadActual] = 1;
        cantidadActual++;
        return true;
    }

    public void RecargarCompleto()
    {
        cantidadActual = capacidadMaxima;
        for (int i = 0; i < capacidadMaxima; i++)
        {
            arrayBalas[i] = 1;
        }
    }
}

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

public class IntercambioMiListaArray
{
    private string[] datos;
    private int cantidad;

    public IntercambioMiListaArray(int capacidadInicial = 4)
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
