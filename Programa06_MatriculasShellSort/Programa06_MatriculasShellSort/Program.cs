using System;

namespace Programa06_MatriculasShellSort
{
    class Program
    {
        static void Main(string[] args)
        {
            GestorMatriculas gestor = new GestorMatriculas();
            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("=========================================================");
                Console.WriteLine(" PROGRAMA 6: ORGANIZACIÓN DE MATRÍCULAS (SHELLSORT)");
                Console.WriteLine("=========================================================");
                Console.WriteLine("1. Capturar al menos 15 matrículas manualmente");
                Console.WriteLine("2. Generar secuencia automática de 15 matrículas");
                Console.Write("Seleccione una opción: ");

                int opcion;
                while (!int.TryParse(Console.ReadLine(), out opcion) || (opcion != 1 && opcion != 2))
                {
                    Console.Write("Opción inválida. Ingrese 1 o 2: ");
                }

                int[] matriculas = (opcion == 1) ? CapturarMatriculas() : GenerarMatriculas(15);

                gestor.MostrarMatriculas(matriculas, "MATRÍCULAS ORIGINALES");
                gestor.OrdenarMatriculas(matriculas);
                gestor.MostrarMatriculas(matriculas, "MATRÍCULAS ORDENADAS ASCENDENTEMENTE");

                Console.WriteLine($"\nPasadas de intervalo (gap): {gestor.PasadasGap}");
                Console.WriteLine($"Comparaciones realizadas   : {gestor.Comparaciones}");

                Console.Write("\n¿Desea repetir el proceso con otra secuencia de datos? (S/N): ");
                string resp = Console.ReadLine()?.Trim().ToUpper();
                continuar = (resp == "S" || resp == "SI" || resp == "SÍ");
            }

            Console.WriteLine("Programa finalizado.");
        }

        static int[] CapturarMatriculas()
        {
            int cantidad;
            do
            {
                Console.Write("Ingrese la cantidad de matrículas (mínimo 15): ");
            } while (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad < 15);

            int[] arr = new int[cantidad];
            for (int i = 0; i < cantidad; i++)
            {
                do
                {
                    Console.Write($"Matrícula #{i + 1} (entero positivo, ej. 20240105): ");
                } while (!int.TryParse(Console.ReadLine(), out arr[i]) || arr[i] <= 0);
            }
            return arr;
        }

        static int[] GenerarMatriculas(int cantidad)
        {
            Random rnd = new Random();
            int[] arr = new int[cantidad];
            for (int i = 0; i < cantidad; i++)
            {
                arr[i] = rnd.Next(20200001, 20269999);
            }
            return arr;
        }
    }
}
