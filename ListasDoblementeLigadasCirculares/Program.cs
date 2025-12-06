using System;

namespace ListasDoblementeLigadasCirculares
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ListasDoblementeLigadasCirculares lista = new ListasDoblementeLigadasCirculares();
            int opcion;

            do
            {
                Console.WriteLine("===== LISTA DOBLEMENTE LIGADA CIRCULAR =====");
                Console.WriteLine("1. Insertar al inicio");
                Console.WriteLine("2. Insertar al final");
                Console.WriteLine("3. Eliminar un dato");
                Console.WriteLine("4. Recorrer hacia adelante");
                Console.WriteLine("5. Recorrer hacia atrás");
                Console.WriteLine("6. Salir");
                Console.Write("Elige una opción: ");

                int.TryParse(Console.ReadLine(), out opcion);
                Console.WriteLine();

                switch (opcion)
                {
                    case 1:
                        Console.Write("Dato a insertar al inicio: ");
                        int datoInicio = int.Parse(Console.ReadLine());
                        lista.InsertarAlInicio(datoInicio);
                        break;

                    case 2:
                        Console.Write("Dato a insertar al final: ");
                        int datoFinal = int.Parse(Console.ReadLine());
                        lista.InsertarAlFinal(datoFinal);
                        break;

                    case 3:
                        Console.Write("Dato a eliminar: ");
                        int datoEliminar = int.Parse(Console.ReadLine());
                        lista.Eliminar(datoEliminar);
                        break;

                    case 4:
                        lista.RecorrerHaciaAdelante();
                        break;

                    case 5:
                        lista.RecorrerHaciaAtras();
                        break;

                    case 6:
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

                Console.WriteLine();
            } while (opcion != 6);
        }
    }
}
