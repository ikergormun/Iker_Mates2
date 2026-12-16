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
        // Pila vacía, no hay cima que mirar
        if (EstaVacia()) return null;

        // Solo lee el dato, "cima" no se toca, así que el elemento sigue en la pila
        return cima.dato;
    }

    //8.Invertir un Array usando una Pila: Escribe una función en C# que reciba un array de nombres de niveles string[] niveles y utilice una instancia de tu clase
    // MiPilaMovimientos para invertir el orden de los elementos del array (apilando todos primero y desapilándolos después).

    // Invierte el array usando una pila. Coste O(n): una pasada para apilar y otra para desapilar.
    // Es "static" para poder llamarlo sin crear un objeto. MiPilaMovimientos.InvertirNiveles(array)
    public static void InvertirNiveles(string[] niveles)
    {
        // Si el array no existe, no hay nada que invertir
        if (niveles == null) return;

        MiPilaMovimientos pila = new MiPilaMovimientos();

        // 1) Se apilan todos los elementos en orden (el primero queda al fondo, el último en la cima)
        for (int i = 0; i < niveles.Length; i++)
        {
            pila.Apilar(niveles[i]);
        }

        // 2) Desapilamos y rellenamos el array desde el principio.
        //    El primero en salir es el último que entró, así que queda en la posición 0.
        for (int i = 0; i < niveles.Length; i++)
        {
            niveles[i] = pila.Desapilar();
        }
    }

    //9. Historial de Navegación de Menús: Utiliza un TAD Pila para programar un controlador de menús en Unity (MenuPrincipal -> Opciones -> Audio -> Controles)
    // donde cada vez que el jugador abre una subpantalla se apila su nombre, y cada vez que pulsa la tecla Escape se desapila para volver exactamente a la pantalla anterior.

    public class TADPilasYColas : MonoBehaviour
    {
        // La pila guarda las pantallas anteriores (el historial por el que hemos pasado)
        private MiPilaMovimientos historial;

        // Pantalla que se está mostrando ahora mismo (no está en la pila)
        private string pantallaActual;

        void Start()
        {
            historial = new MiPilaMovimientos();
            pantallaActual = "MenuPrincipal";   // Pantalla de inicio
            Debug.Log("Pantalla actual: " + pantallaActual);
        }

        void Update()
        {
            // Teclas de prueba que simulan los botones del menú
            if (Input.GetKeyDown(KeyCode.Alpha1)) AbrirPantalla("Opciones");
            if (Input.GetKeyDown(KeyCode.Alpha2)) AbrirPantalla("Audio");
            if (Input.GetKeyDown(KeyCode.Alpha3)) AbrirPantalla("Controles");

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Volver();
            }
        }

        public void AbrirPantalla(string nombre)
        {
            // Evitar apilar la misma pantalla que ya se está viendo
            if (nombre == pantallaActual) return;

            historial.Apilar(pantallaActual);   // Guardar la pantalla de la que se sale
            pantallaActual = nombre;            // Se muestra la nueva
            Debug.Log("Abierta: " + pantallaActual);
        }

        public void Volver()
        {
            // Si la pila está vacía estamos en MenuPrincipal.
            if (historial.EstaVacia())
            {
                Debug.Log("Ya estás en " + pantallaActual + ", no hay pantalla anterior");
                return;
            }

            pantallaActual = historial.Desapilar();   // La cima es la pantalla anterior
            Debug.Log("Vuelves a: " + pantallaActual);
        }
    }

    //10. Cola Circular de Turnos de Combate: Utilizando la clase MiColaEnemigos del apartado 3.3, programa un método string SiguienteTurno() para un RPG por turnos:
    //debe desencolar al combatiente que está en el frente para que actúe y, si sigue vivo, volver a encolarlo inmediatamente al final de la cola para que espere su próximo turno.

    public class MiColaEnemigos
    {
        private Nodo frente; // Por donde salen (Dequeue)
        private Nodo final;  // Por donde entran (Enqueue)

        public bool EstaVacia()
        {
            return frente == null;
        }

        // Encolar al final: Coste O(1)
        public void Encolar(string tipoEnemigo)
        {
            Nodo nuevo = new Nodo(tipoEnemigo);
            if (EstaVacia())
            {
                frente = nuevo;
                final = nuevo;
            }
            else
            {
                final.siguiente = nuevo;
                final = nuevo;
            }
        }

        // Desencolar por el frente: Coste O(1)
        public string Desencolar()
        {
            if (EstaVacia()) return null;

            string enemigoSiguiente = frente.dato;
            frente = frente.siguiente;

            if (frente == null)
            {
                final = null;
            }
            return enemigoSiguiente;
        }
    }

    //Ej 10.
    public class Combatiente
    {
        public string nombre;
        public int vida;

        public Combatiente(string nombreCombatiente, int vidaInicial)
        {
            nombre = nombreCombatiente;
            vida = vidaInicial;
        }
    }

    // Gestor de turnos de un RPG: cola circular de combatientes.
    public class GestorTurnos
    {
        private MiColaEnemigos cola = new MiColaEnemigos();   // Orden de los turnos (solo nombres)
        private Combatiente[] combatientes;                   // Registro con la vida de cada uno
        private int cantidad = 0;

        public GestorTurnos(int capacidadMaxima)
        {
            combatientes = new Combatiente[capacidadMaxima];
        }

        // Registra un combatiente, se guarda en el array y se mete en la cola.
        // Devuelve false si ya no caben más.
        public bool AñadirCombatiente(string nombre, int puntosVida)
        {
            if (cantidad == combatientes.Length) return false;

            combatientes[cantidad] = new Combatiente(nombre, puntosVida);
            cantidad++;
            cola.Encolar(nombre);
            return true;
        }

        // Aplica daño (si la vida llega a 0 o menos, está muerto)
        public void RecibirDaño(string nombre, int daño)
        {
            Combatiente c = Buscar(nombre);
            if (c != null)
            {
                c.vida -= daño;
            }
        }

        // Recorre el array hasta encontrar al combatiente con ese nombre
        private Combatiente Buscar(string nombre)
        {
            for (int i = 0; i < cantidad; i++)
            {
                if (combatientes[i].nombre == nombre)
                {
                    return combatientes[i];
                }
            }
            return null;   // No existe
        }

        private bool EstaVivo(string nombre)
        {
            Combatiente c = Buscar(nombre);
            return c != null && c.vida > 0;
        }

        // Devuelve quién actúa ahora y lo vuelve a poner al final si sigue vivo.
        // Devuelve null si ya no queda nadie vivo.
        public string SiguienteTurno()
        {
            // Sacamos del frente. Si murió mientras esperaba, lo descartamos (no se reencola)
            string combatiente = cola.Desencolar();
            while (combatiente != null && !EstaVivo(combatiente))
            {
                combatiente = cola.Desencolar();
            }

            // La cola se vació.
            if (combatiente == null) return null;

            // Sigue vivo, vuelve al final de la cola
            cola.Encolar(combatiente);

            return combatiente;
        }
    }
}