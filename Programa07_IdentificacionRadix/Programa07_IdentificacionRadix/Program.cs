using System;

namespace Programa07_IdentificacionRadix
{
    class Program
    {
        static void Main(string[] args)
        {
            OrdenadorRadix radix = new OrdenadorRadix();
            int[] ids = GenerarAleatorios(12);
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("=========================================================");
                Console.WriteLine(" PROGRAMA 7: NÚMEROS DE IDENTIFICACIÓN (RADIX SORT)");
                Console.WriteLine("=========================================================");
                Console.WriteLine("1. Generar números de identificación aleatorios");
                Console.WriteLine("2. Capturar números enteros no negativos manualmente");
                Console.WriteLine("3. Ordenar con Radix Sort (ver paso a paso por dígitos)");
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
                        ids = GenerarAleatorios(12);
                        radix.MostrarArreglo(ids, "IDENTIFICADORES GENERADOS");
                        Console.ReadKey();
                        break;

                    case 2:
                        ids = CapturarNumerosNoNegativos();
                        Console.WriteLine("Datos capturados correctamente.");
                        Console.ReadKey();
                        break;

                    case 3:
                        int[] copia = (int[])ids.Clone();
                        radix.MostrarArreglo(copia, "ANTES DE RADIX SORT");
                        Console.WriteLine("\nProcesando distribución por dígitos:");
                        radix.Ordenar(copia);
                        radix.MostrarArreglo(copia, "DESPUÉS DE RADIX SORT");
                        Console.ReadKey();
                        break;

                    case 0:
                        Console.WriteLine("Saliendo...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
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
                arr[i] = rnd.Next(10, 9999);
            }
            return arr;
        }

        static int[] CapturarNumerosNoNegativos()
        {
            int n;
            do
            {
                Console.Write("Cantidad de números a capturar (mínimo 2): ");
            } while (!int.TryParse(Console.ReadLine(), out n) || n < 2);

            int[] arr = new int[n];
            for (int i = 0; i < n; i++)
            {
                do
                {
                    Console.Write($"ID #{i + 1} (entero >= 0): ");
                } while (!int.TryParse(Console.ReadLine(), out arr[i]) || arr[i] < 0);
            }
            return arr;
        }
    }
}
