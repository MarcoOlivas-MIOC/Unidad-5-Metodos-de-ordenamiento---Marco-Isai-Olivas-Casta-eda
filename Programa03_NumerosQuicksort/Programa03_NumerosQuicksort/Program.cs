using System;

namespace Programa03_NumerosQuicksort
{
    class Program
    {
        static void Main(string[] args)
        {
            OrdenadorQuicksort quicksort = new OrdenadorQuicksort();
            int[] numeros = GenerarAleatorios(20);
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("=========================================================");
                Console.WriteLine(" PROGRAMA 3: CLASIFICACIÓN DE NÚMEROS CON QUICKSORT");
                Console.WriteLine("=========================================================");
                Console.WriteLine("1. Generar 20 números enteros aleatorios");
                Console.WriteLine("2. Capturar 20 números enteros manualmente");
                Console.WriteLine("3. Ordenar con Quicksort y mostrar métricas");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Entrada inválida.");
                    Console.ReadKey();
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        numeros = GenerarAleatorios(20);
                        quicksort.MostrarArreglo(numeros, "20 NÚMEROS GENERADOS");
                        Console.ReadKey();
                        break;

                    case 2:
                        numeros = CapturarNumeros(20);
                        Console.WriteLine("Números capturados exitosamente.");
                        Console.ReadKey();
                        break;

                    case 3:
                        int[] copia = (int[])numeros.Clone();
                        quicksort.MostrarArreglo(copia, "ARREGLO ANTES DE QUICKSORT");
                        quicksort.Ordenar(copia);
                        quicksort.MostrarArreglo(copia, "ARREGLO DESPUÉS DE QUICKSORT");
                        Console.WriteLine($"Comparaciones realizadas     : {quicksort.Comparaciones}");
                        Console.WriteLine($"Llamadas recursivas totales  : {quicksort.LlamadasRecursivas}");
                        Console.ReadKey();
                        break;

                    case 0:
                        Console.WriteLine("Saliendo...");
                        break;

                    default:
                        Console.WriteLine("Opción incorrecta.");
                        Console.ReadKey();
                        break;
                }

            } while (opcion != 0);
        }

        static int[] GenerarAleatorios(int cantidad)
        {
            Random rnd = new Random();
            int[] arr = new int[cantidad];
            for (int i = 0; i < cantidad; i++)
            {
                arr[i] = rnd.Next(1, 500);
            }
            return arr;
        }

        static int[] CapturarNumeros(int cantidad)
        {
            int[] arr = new int[cantidad];
            Console.WriteLine($"Ingrese {cantidad} números enteros:");
            for (int i = 0; i < cantidad; i++)
            {
                while (true)
                {
                    Console.Write($"Número #{i + 1}: ");
                    if (int.TryParse(Console.ReadLine(), out arr[i]))
                        break;
                    Console.WriteLine("Debe ingresar un número entero válido.");
                }
            }
            return arr;
        }
    }
}
