using System;

namespace ListasDoblementeLigadasCirculares
{
    internal class ListasDoblementeLigadasCirculares
    {
        private Nodo cabeza; // Referencia al primer nodo

        public bool EstaVacia => cabeza == null;

        // Inserta al inicio de la lista
        public void InsertarAlInicio(int dato)
        {
            Nodo nuevo = new Nodo(dato);

            if (cabeza == null)
            {
                // Primer nodo: se apunta a sí mismo en ambas direcciones
                cabeza = nuevo;
                cabeza.Siguiente = cabeza;
                cabeza.Anterior = cabeza;
            }
            else
            {
                Nodo ultimo = cabeza.Anterior;

                nuevo.Siguiente = cabeza;
                nuevo.Anterior = ultimo;

                ultimo.Siguiente = nuevo;
                cabeza.Anterior = nuevo;

                cabeza = nuevo; // Nuevo nodo ahora es la cabeza
            }
        }

        // Inserta al final de la lista
        public void InsertarAlFinal(int dato)
        {
            Nodo nuevo = new Nodo(dato);

            if (cabeza == null)
            {
                cabeza = nuevo;
                cabeza.Siguiente = cabeza;
                cabeza.Anterior = cabeza;
            }
            else
            {
                Nodo ultimo = cabeza.Anterior;

                nuevo.Siguiente = cabeza;
                nuevo.Anterior = ultimo;

                ultimo.Siguiente = nuevo;
                cabeza.Anterior = nuevo;
            }
        }

        // Elimina el primer nodo que contenga ese dato
        public bool Eliminar(int dato)
        {
            if (EstaVacia)
            {
                Console.WriteLine("La lista está vacía.");
                return false;
            }

            Nodo actual = cabeza;
            Nodo anterior = null;
            bool encontrado = false;

            // Como es circular, usamos do-while
            do
            {
                if (actual.Dato == dato)
                {
                    encontrado = true;
                    break;
                }

                anterior = actual;
                actual = actual.Siguiente;
            } while (actual != cabeza);

            if (!encontrado)
            {
                Console.WriteLine("El dato no se encontró en la lista.");
                return false;
            }

            // Caso: solo hay un nodo
            if (actual == cabeza && actual.Siguiente == cabeza)
            {
                cabeza = null;
            }
            // Caso: se elimina la cabeza pero hay más nodos
            else if (actual == cabeza)
            {
                Nodo ultimo = cabeza.Anterior;

                cabeza = cabeza.Siguiente;
                cabeza.Anterior = ultimo;
                ultimo.Siguiente = cabeza;
            }
            else
            {
                // Nodo en medio o al final
                Nodo sig = actual.Siguiente;
                Nodo ant = actual.Anterior;

                ant.Siguiente = sig;
                sig.Anterior = ant;
            }

            Console.WriteLine($"Se eliminó el nodo con dato: {dato}");
            return true;
        }

        // Recorre la lista de izquierda a derecha (hacia adelante)
        public void RecorrerHaciaAdelante()
        {
            if (EstaVacia)
            {
                Console.WriteLine("La lista está vacía.");
                return;
            }

            Nodo actual = cabeza;

            Console.WriteLine("Recorrido hacia adelante:");
            do
            {
                Console.Write($"[{actual.Dato}] ");
                actual = actual.Siguiente;
            } while (actual != cabeza);

            Console.WriteLine();
        }

        // Recorre la lista de derecha a izquierda (hacia atrás)
        public void RecorrerHaciaAtras()
        {
            if (EstaVacia)
            {
                Console.WriteLine("La lista está vacía.");
                return;
            }

            Nodo ultimo = cabeza.Anterior;
            Nodo actual = ultimo;

            Console.WriteLine("Recorrido hacia atrás:");
            do
            {
                Console.Write($"[{actual.Dato}] ");
                actual = actual.Anterior;
            } while (actual != ultimo);

            Console.WriteLine();
        }
    }
}
