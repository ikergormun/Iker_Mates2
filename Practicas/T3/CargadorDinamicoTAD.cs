using UnityEngine;
// Nodo que representa cada bala individual en la Memoria Libre (Heap)
public class NodoBala
{
    public string tipoBala; // Ej: "Estándar", "Incendiaria", "Perforante"
    public NodoBala siguiente;

    public NodoBala(string tipo)
    {
        tipoBala = tipo;
        siguiente = null;
    }
}

public class CargadorDinamicoTAD
{
    // === ENCAPSULACIÓN ===
    // Sustituimos el array fijo por una referencia a la cima de la pila de balas
    private NodoBala cima;
    private int cantidadActual;
    private int capacidadMaxima;

    public CargadorDinamicoTAD(int capacidadN)
    {
        capacidadMaxima = capacidadN;
        cima = null;
        cantidadActual = 0;
        RecargarCompleto(); // Empezamos con el cargador lleno
    }

    // === MÉTODOS DE CONSULTA ===
    public bool EstaVacia()
    {
        return cima == null;
    }

    public bool EstaLlena()
    {
        return cantidadActual == capacidadMaxima;
    }

    public int BalasRestantes()
    {
        return cantidadActual;
    }

    // === MÉTODOS DE ACCESO (MISMA VISIÓN LÓGICA) ===

    // Disparar (equivale a Desapilar / Pop): Coste O(1)
    public bool Disparar()
    {
        if (EstaVacia())
        {
            return false;
        }

        // La bala de la cima sale disparada y la cima baja a la siguiente bala.
        // El nodo antiguo queda huérfano para el Garbage Collector.
        cima = cima.siguiente;
        cantidadActual--;
        return true;
    }

    // RecargarUnaBala (equivale a Apilar / Push): Coste O(1)
    public bool RecargarUnaBala()
    {
        if (EstaLlena())
        {
            return false;
        }

        NodoBala nuevaBala = new NodoBala("Estándar");
        nuevaBala.siguiente = cima; // La nueva bala apunta a la que estaba arriba
        cima = nuevaBala;           // Ahora la nueva bala está en la cima
        cantidadActual++;
        return true;
    }

    // RecargarCompleto: llena hasta alcanzar capacidadMaxima
    public void RecargarCompleto()
    {
        while (!EstaLlena())
        {
            RecargarUnaBala();
        }
    }
}
