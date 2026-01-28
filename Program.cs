using System;
using System.Collections.Generic;

namespace Guia02_EstructurasLineales_Colas
{
    // Clase principal del programa
    class Program
    {
        static void Main(string[] args)
        {
            // Definición del número total de asientos disponibles
            int totalAsientos = 30;

            // Creación de la cola que almacenará a las personas en orden de llegada
            Queue<string> colaPersonas = new Queue<string>();

            Console.WriteLine("=======================================");
            Console.WriteLine(" SISTEMA DE ASIGNACIÓN DE ASIENTOS ");
            Console.WriteLine("=======================================");
            Console.WriteLine("Los asientos se asignan respetando el orden de llegada.\n");

            // Registro de personas mientras existan asientos disponibles
            for (int i = 1; i <= totalAsientos; i++)
            {
                Console.Write("Ingrese el nombre de la persona " + i + ": ");
                string nombre = Console.ReadLine();

                // Se agrega la persona al final de la cola (FIFO)
                colaPersonas.Enqueue(nombre);

                Console.WriteLine("Asiento asignado correctamente a: " + nombre);
                Console.WriteLine("Asientos disponibles restantes: " + (totalAsientos - i));
                Console.WriteLine();
            }

            // Mensaje cuando ya no existen asientos disponibles
            Console.WriteLine("Todos los asientos han sido asignados.");

            Console.WriteLine("\n=== LISTA FINAL DE PERSONAS CON ASIENTO ===");

            int numeroAsiento = 1;

            // Se recorre la cola para mostrar el orden final de asignación
            while (colaPersonas.Count > 0)
            {
                // Se retira la persona del inicio de la cola
                string persona = colaPersonas.Dequeue();

                Console.WriteLine("Asiento #" + numeroAsiento + " -> " + persona);
                numeroAsiento++;
            }

            Console.WriteLine("\nProceso finalizado. Presione una tecla para salir.");
            Console.ReadKey();
        }
    }
}
