using UnityEngine;      // Necesario para Debug.Log
using System.Text;      // Necesario para StringBuilder


//4. Recorrido de Nodos enlazados: Añade a la clase MiListaEnlazada del apartado 3.2 un método void MostrarComboEnConsola()
//que recorra todos los nodos desde la cabeza hasta null e imprima en la consola de Unity la cadena de ataques con formato
//"Espadazo -> Escudo -> Fuego -> null".Cada Nodo es una pieza independiente en la Memoria Libre (Heap)
public class Nodo
{
    public string dato;
    public Nodo siguiente;

    public Nodo(string datoNodo)
    {
        dato = datoNodo;
        siguiente = null;
    }
}

public class MiListaEnlazada
{
    // Protegemos la referencia al primero
    private Nodo cabeza;
    private int cantidad;

    // Constructor: la lista empieza vacía
    public MiListaEnlazada()
    {
        cabeza = null;
        cantidad = 0;
    }

    public int Cantidad()
    {
        return cantidad;
    }

    // Insertar al principio es instantáneo O(1): ¡no desplazamos nada!
    public void InsertarAlPrincipio(string nuevoDato)
    {
        Nodo nuevoNodo = new Nodo(nuevoDato);
        nuevoNodo.siguiente = cabeza; // El nuevo nodo apunta a la antigua cabeza
        cabeza = nuevoNodo;           // La cabeza pasa a ser el nuevo nodo
        cantidad++;
    }

    // Insertar al final recorriendo los enlaces: Coste O(n)
    public void InsertarAlFinal(string nuevoDato)
    {
        Nodo nuevoNodo = new Nodo(nuevoDato);

        if (cabeza == null)
        {
            cabeza = nuevoNodo;
        }
        else
        {
            Nodo actual = cabeza;
            // Avanzamos siguiendo las flechas hasta llegar al último nodo
            while (actual.siguiente != null)
            {
                actual = actual.siguiente;
            }
            actual.siguiente = nuevoNodo;
        }
        cantidad++;
    }
    // Eliminar la primera aparición de un dato puenteando su enlace
    public bool Eliminar(string datoBuscado)
    {
        if (cabeza == null) return false;

        // Caso especial: el nodo a borrar es la propia cabeza
        if (cabeza.dato == datoBuscado)
        {
            cabeza = cabeza.siguiente; // El antiguo primer nodo queda para el GC
            cantidad--;
            return true;
        }

        Nodo actual = cabeza;
        while (actual.siguiente != null)
        {
            if (actual.siguiente.dato == datoBuscado)
            {
                // Puenteamos el nodo a eliminar: el anterior apunta al siguiente del borrado
                actual.siguiente = actual.siguiente.siguiente;
                cantidad--;
                return true;
            }
            actual = actual.siguiente;
        }
        return false;
    }
    //  (Ejercicio 4)
    // Recorre la lista desde la cabeza hasta null y la imprime en la consola de Unity.
    // Coste O(n): hay que visitar cada nodo una vez.

    /*Version con StringBuilder
    public void MostrarComboEnConsola()
    {
        // StringBuilder evita crear un string nuevo en cada concatenación
        StringBuilder combo = new StringBuilder();

        // Variable auxiliar para NO perder la referencia a "cabeza"
        Nodo actual = cabeza;

        // Avanzamos siguiendo los enlaces hasta salirnos de la lista
        while (actual != null)
        {
            combo.Append(actual.dato);
            combo.Append(" -> ");
            actual = actual.siguiente; // Saltamos al siguiente nodo
        }

        // Al salir del bucle, actual == null: lo añadimos como final de la cadena
        combo.Append("null");

        Debug.Log(combo.ToString());
    }
    */
    //Version con String
    public void MostrarComboEnConsola()
    {
        string combo = "";              // Empezamos con un texto vacío
        Nodo actual = cabeza;

        while (actual != null)
        {
            combo = combo + actual.dato + " -> ";   // Pegamos dato y flecha
            actual = actual.siguiente;
        }

        combo = combo + "null";         // Cerramos la cadena

        Debug.Log(combo);               // Ya es un string: se pasa directamente
    }

    //5. Contar apariciones en Lista Enlazada: Implementa dentro de MiListaEnlazada el método int ContarRepeticiones(string ataque)
    //que recorra los nodos enlazados y devuelva cuántas veces aparece ese ataque en el combo.
    // Coste O(n): hay que visitar todos los nodos, porque puede repetirse en cualquier sitio.
    public int ContarRepeticiones(string ataque)
    {
        int contador = 0;           // Empezamos sin ninguna aparición
        Nodo actual = cabeza;       // Copia de la flecha para no perder la cabeza

        // while (actual != null): visitamos TODOS los nodos, incluido el último
        while (actual != null)
        {
            // Si el dato de este nodo coincide con el ataque buscado, sumamos 1
            if (actual.dato == ataque)
            {
                contador++;
            }
            actual = actual.siguiente;  // Avanzamos al siguiente nodo
        }

        return contador;            // Si la lista estaba vacía, devuelve 0
    }

    //6. Obtener el último Nodo: Implementa en MiListaEnlazada el método string ObtenerUltimo() que devuelva el dato guardado en el último nodo de la lista (o null si está vacía).
    //¿Cuál es su coste en Notación $O$ Grande? ¿Cómo podrías conseguir que ese coste pasara a ser $O(1)$ añadiendo un nuevo atributo privado?

    // Coste O(n): hay que recorrer todos los nodos desde la cabeza.
    public string ObtenerUltimo()
    {
        // Caso especial: lista vacía, no hay último nodo
        if (cabeza == null)
        {
            return null;
        }

        Nodo actual = cabeza;

        // Avanzamos hasta que actual sea el último nodo (su siguiente es null)
        while (actual.siguiente != null)
        {
            actual = actual.siguiente;
        }

        return actual.dato;
    }

    //O(n). Para llegar al último nodo hay que seguir las flechas una a una desde la cabeza, pasando por los n nodos. No se puede saltar directamente como en un array.

    //O(1):
    //private Nodo final;      // NUEVO: flecha al último nodo
    //public string ObtenerUltimo() {
    //if (final == null) return null;
    //return final.dato;          // Acceso directo: O(1)

    //El precio es que ahora hay que mantener final actualizado en todos los métodos que modifican la lista.



    // ===== EJERCICIO EXTRA: imprimir en orden inverso =====

    // --- Versión recursiva ---
    // Método público: quien lo llama no necesita pasar ningún nodo (encapsulación)
    public void MostrarInversoRecursivo()
    {
        MostrarInversoRec(cabeza);
    }

    // Método privado auxiliar que hace la recursión sobre un nodo
    private void MostrarInversoRec(Nodo nodo)
    {
        // CASO BASE: hemos llegado a null (más allá del último nodo)
        if (nodo == null) return;

        // CASO RECURSIVO: primero bajamos hasta el final de la lista...
        MostrarInversoRec(nodo.siguiente);

        // ...y solo al volver (cuando la Pila de Ejecución se deshace) imprimimos.
        // Por eso sale del último al primero.
        Debug.Log(nodo.dato);
    }

    // --- Versión iterativa con Pila ---
    public void MostrarInversoIterativo()
    {
        MiPilaMovimientos pila = new MiPilaMovimientos();

        // 1) Recorremos de principio a fin apilando cada dato
        Nodo actual = cabeza;
        while (actual != null)
        {
            pila.Apilar(actual.dato);
            actual = actual.siguiente;
        }

        // 2) Desapilamos: el último que entró (último nodo) sale el primero
        while (!pila.EstaVacia())
        {
            Debug.Log(pila.Desapilar());
        }
    }
}