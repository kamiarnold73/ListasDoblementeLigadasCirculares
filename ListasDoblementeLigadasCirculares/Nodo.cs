using System;

namespace ListasDoblementeLigadasCirculares
{
    // Representa un nodo de la lista doblemente ligada circular
    internal class Nodo
    {
        public int Dato { get; set; }
        public Nodo Siguiente { get; set; }
        public Nodo Anterior { get; set; }

        public Nodo(int dato)
        {
            Dato = dato;
            Siguiente = null;
            Anterior = null;
        }
    }
}
