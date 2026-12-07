using System;

namespace Programa05_TiemposShellSort
{
    class Program
    {
        static void Main(string[] args)
        {
            OrdenadorShell shell = new OrdenadorShell();
            double[] tiempos = GenerarTiemposAleatorios(12);
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("=========================================================");
                Console.WriteLine(" PROGRAMA 5: TIEMPOS DE EJECUCIÓN CON SHELLSORT");
                Console.WriteLine("=========================================================");
                Console.WriteLine("1. Generar tiempos de ejecución aleatorios (ms)");
                Console.WriteLine("2. Capturar tiempos de ejecución manualmente");
                Console.WriteLine("3. Ordenar tiempos mediante ShellSort");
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
                        tiempos = GenerarTiemposAleatorios(12);
                        shell.MostrarTiempos(tiempos, "TIEMPOS GENERADOS (ms)");
                        Console.ReadKey();
                        break;

                    case 2:
                        tiempos = CapturarTiempos();
                        Console.WriteLine("Tiempos guardados correctamente.");
                        Console.ReadKey();
                        break;

                    case 3:
                        double[] copia = (double[])tiempos.Clone();
                        shell.MostrarTiempos(copia, "TIEMPOS ORIGINALES");
                        shell.OrdenarTiempos(copia);
                        shell.MostrarTiempos(copia, "TIEMPOS ORDENADOS (SHELLSORT)");
                        Console.WriteLine($"\nComparaciones realizadas: {shell.Comparaciones}");
                        Console.WriteLine($"Movimientos realizados  : {shell.Movimientos}");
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

        static double[] GenerarTiemposAleatorios(int cantidad)
        {
            Random rnd = new Random();
            double[] arr = new double[cantidad];
            for (int i = 0; i < cantidad; i++)
            {
                arr[i] = Math.Round(rnd.NextDouble() * 250 + 5, 3);
            }
            return arr;
        }

        static double[] CapturarTiempos()
        {
            int n;
            do
            {
                Console.Write("¿Cuántas mediciones desea ingresar? (mínimo 2): ");
            } while (!int.TryParse(Console.ReadLine(), out n) || n < 2);

            double[] arr = new double[n];
            for (int i = 0; i < n; i++)
            {
                do
                {
                    Console.Write($"Tiempo #{i + 1} en ms (> 0): ");
                } while (!double.TryParse(Console.ReadLine(), out arr[i]) || arr[i] <= 0);
            }
            return arr;
        }
    }
}
