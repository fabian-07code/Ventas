using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;

namespace Ventas
{

    /// <summary>
    /// Nombre: Alberto Fabian Garcia Lopez 
    /// Fecha: 24/08/26
    /// </summary>
    internal class Program
    {
        static List<string> Vendedores = new List<string>();
        static List<int> Ventas = new List<int>();
        static void Main(string[] args)
        {

            int opcion;


            while (true)

            {
                Console.WriteLine("\n===== SISTEMA DE VENTAS =====");
                Console.WriteLine("1. Registrar ventas");
                Console.WriteLine("2. Evaluar ventas");
                Console.WriteLine("3. Mostrar estadísticas");
                Console.WriteLine("4. Mostrar vendedores");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        RegistrarVentas();
                        break;

                    case 2:
                        EvaluarVentas();
                        break;
                    case 3:
                        Estadisticas();
                        break;
                    case 4:
                        MostrarVendedores();

                        break;

                    case 5:
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

            }




        }

        /// <summary>
        /// Regitras ventas 
        /// </summary>
        static void RegistrarVentas()
        {
            Console.WriteLine("Ventas realizadas");
            int venntas = int.Parse(Console.ReadLine());

            for (int i = 0; i < venntas; i++)
            {
                Console.WriteLine("Nombre del vendedor:");
                string nombre = Console.ReadLine();

                Console.WriteLine("Monto de la venta:");
                int monto = int.Parse(Console.ReadLine());

                Vendedores.Add(nombre);
                Ventas.Add(monto);

                Console.WriteLine("Venta registrada correctamente.");

                break;


            }

        }

        /// <summary>
        /// Evalua Las ventas 
        /// </summary>
        static void EvaluarVentas()
        {


            for (int i = 0; i < Ventas.Count; i++)
            {
                if (Ventas[i] < 1000)
                {
                    Console.WriteLine($"Venta Baja: {Vendedores[i]}");
                }
                else if (Ventas[i] > 1000 && Ventas[i] <= 4999)
                {
                    Console.WriteLine($"Venta Media: {Vendedores[i]}");
                }
                else
                {
                    Console.WriteLine($"Venta Alta: {Vendedores[i]}");
                }
            }
        }
        /// <summary>
        /// Saca estadisticas de las ventas realizadas 
        /// </summary>
        static void Estadisticas()
        {
            int ventaAlta = 0;
            int ventaMedia = 0;
            int ventaBaja = 0;
            double sumaTotal = 0;

            for (int i = 0; i < Ventas.Count; i++)
            {
                sumaTotal += Ventas[i];

                if (Ventas[i] < 1000)
                {
                    ventaBaja++;
                }
                else if (Ventas[i] >= 1000 && Ventas[i] <= 4999)
                {
                    ventaMedia++;
                }
                else
                {
                    ventaAlta++;
                }
            }

            double promedio = sumaTotal / Ventas.Count;

            Console.WriteLine("Total de ventas: " + Ventas.Count);
            Console.WriteLine("Cantidad de ventas bajas: " + ventaBaja);
            Console.WriteLine("Cantidad de ventas medias: " + ventaMedia);
            Console.WriteLine("Cantidad de ventas altas: " + ventaAlta);
            Console.WriteLine("Promedio de ventas: " + promedio);
        }

        /// <summary>
        /// Muestra los vendedores
        /// </summary>

        static void MostrarVendedores()
        {
            Console.WriteLine("Lista de vendedores:");
            for (int i = 0; i < Vendedores.Count; i++)
            {
                Console.WriteLine($"Vendedor: {Vendedores[i]}, Venta: {Ventas[i]}");
            }
        }
    }
}
