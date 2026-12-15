using UnityEngine;

public class MiPilaMovimientos
{
    private Nodo cima; // Apunta siempre al último elemento apilado

    public bool EstaVacia()
    {
        return cima == null;
    }

    // Apilar (Push): Coste O(1)
    public void Apilar(string movimiento)
    {
        Nodo nuevo = new Nodo(movimiento);
        nuevo.siguiente = cima;
        cima = nuevo;
    }

    // Desapilar (Pop): Coste O(1)
    public string Desapilar()
    {
        if (EstaVacia()) return null;

        string ultimoMovimiento = cima.dato;
        cima = cima.siguiente; // La cima baja al plato inferior
        return ultimoMovimiento;
    }

    // 7.Cima sin desapilar (Peek): Añade a la clase MiPilaMovimientos del apartado 3.3 el método string VerCima() que devuelva cuál fue el último movimiento
    // guardado en la cima de la pila pero sin eliminarlo de ella.

    // Devuelve el dato de la cima sin eliminarla (Peek). Coste O(1).
    public string VerCima()
    {
        // Pila vacía: no hay cima que mirar
        if (EstaVacia()) return null;

        // Solo leemos el dato: no tocamos "cima", así que el elemento sigue en la pila
        return cima.dato;
    }
}