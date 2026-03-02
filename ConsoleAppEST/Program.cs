using System;
using System.Collections.Generic;

namespace ProgramacionEstructurada22
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int cantidadPersonas = SolicitarCantidadPersonas();

            if (cantidadPersonas == 1)
            {
                Console.Write("\nIngresa el nombre de la persona: ");
                string nombrePersona = Console.ReadLine();

                int edadPersona = SolicitarEdad(nombrePersona);

                if (edadPersona >= 18)
                    Console.WriteLine($"\n{nombrePersona} es mayor de edad.");
                else
                    Console.WriteLine($"\n{nombrePersona} es menor de edad.");
            }
            else
            {
                List<string> nombresGeneral = new List<string>();
                List<int> edadesGeneral = new List<int>();

                List<string> nombresMayores = new List<string>();
                List<int> edadesMayores = new List<int>();

                List<string> nombresMenores = new List<string>();
                List<int> edadesMenores = new List<int>();

                for (int i = 1; i <= cantidadPersonas; i++)
                {
                    Console.Write($"\nIngresa el nombre de la persona {i}: ");
                    string nombrePersona = Console.ReadLine();

                    int edadPersona = SolicitarEdad(nombrePersona);

                    nombresGeneral.Add(nombrePersona);
                    edadesGeneral.Add(edadPersona);

                    if (edadPersona >= 18)
                    {
                        nombresMayores.Add(nombrePersona);
                        edadesMayores.Add(edadPersona);
                    }
                    else
                    {
                        nombresMenores.Add(nombrePersona);
                        edadesMenores.Add(edadPersona);
                    }
                }

                MostrarLista("LISTA GENERAL DE PERSONAS", nombresGeneral, edadesGeneral);
                MostrarLista("PERSONAS MAYORES DE EDAD", nombresMayores, edadesMayores);
                MostrarLista("PERSONAS MENORES DE EDAD", nombresMenores, edadesMenores);
            }

            Console.WriteLine("\nPrograma finalizado. Presiona cualquier tecla para salir...");
            Console.ReadKey();
        }

        // fun 1
        static int SolicitarCantidadPersonas()
        {
            int cantidad;

            do
            {
                Console.Write("Ingresa la cantidad de personas a registrar (>=1): ");

                if (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad < 1)
                {
                    Console.WriteLine("Valor inválido. Debes ingresar un número mayor o igual a 1.\n");
                }

            } while (cantidad < 1);

            return cantidad;
        }

        // fun 2
        static int SolicitarEdad(string nombre)
        {
            int edad;

            do
            {
                Console.Write($"Ingresa la edad de {nombre}: ");

                if (!int.TryParse(Console.ReadLine(), out edad) || edad < 0)
                {
                    Console.WriteLine("Edad inválida. Ingresa solo números mayores o iguales a 0.\n");
                }

            } while (edad < 0);

            return edad;
        }

        // void
        static void MostrarLista(string titulo, List<string> nombres, List<int> edades)
        {
            if (nombres.Count == 0)
                return;

            Console.WriteLine("\n=================================");
            Console.WriteLine(titulo);
            Console.WriteLine("=================================");

            for (int i = 0; i < nombres.Count; i++)
            {
                Console.WriteLine($"{nombres[i]} - {edades[i]} años");
            }
        }
    }
}