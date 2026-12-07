using System;

namespace Programa01_CalificacionesBurbuja
{
    class Program
    {
        static void Main(string[] args)
        {
            OrdenadorBurbuja gestor = new OrdenadorBurbuja();
            Estudiante[] estudiantes = null;
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("=========================================================");
                Console.WriteLine(" PROGRAMA 1: ORDENAMIENTO DE CALIFICACIONES (BURBUJA)");
                Console.WriteLine("=========================================================");
                Console.WriteLine("1. Capturar estudiantes manualmente");
                Console.WriteLine("2. Generar datos aleatorios de prueba");
                Console.WriteLine("3. Mostrar lista original");
                Console.WriteLine("4. Ordenar de menor a mayor (Ascendente)");
                Console.WriteLine("5. Ordenar de mayor a menor (Descendente)");
                Console.WriteLine("6. Ver estadísticas de calificaciones");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Entrada inválida. Presione una tecla...");
                    Console.ReadKey();
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        estudiantes = CapturarEstudiantes();
                        Console.WriteLine("Datos capturados correctamente.");
                        Console.ReadKey();
                        break;

                    case 2:
                        estudiantes = GenerarAleatorios(10);
                        Console.WriteLine("Se generaron 10 registros aleatorios.");
                        gestor.MostrarLista(estudiantes, "LISTA GENERADA");
                        Console.ReadKey();
                        break;

                    case 3:
                        gestor.MostrarLista(estudiantes, "LISTA ACTUAL DE ESTUDIANTES");
                        Console.ReadKey();
                        break;

                    case 4:
                        if (ValidarDatos(estudiantes))
                        {
                            Estudiante[] copia = ClonarArreglo(estudiantes);
                            gestor.MostrarLista(copia, "LISTA ORIGINAL");
                            gestor.Ordenar(copia, true);
                            gestor.MostrarLista(copia, "LISTA ORDENADA (ASCENDENTE)");
                            Console.WriteLine($"\nComparaciones realizadas: {gestor.Comparaciones}");
                            Console.WriteLine($"Intercambios realizados : {gestor.Intercambios}");
                        }
                        Console.ReadKey();
                        break;

                    case 5:
                        if (ValidarDatos(estudiantes))
                        {
                            Estudiante[] copia = ClonarArreglo(estudiantes);
                            gestor.MostrarLista(copia, "LISTA ORIGINAL");
                            gestor.Ordenar(copia, false);
                            gestor.MostrarLista(copia, "LISTA ORDENADA (DESCENDENTE)");
                            Console.WriteLine($"\nComparaciones realizadas: {gestor.Comparaciones}");
                            Console.WriteLine($"Intercambios realizados : {gestor.Intercambios}");
                        }
                        Console.ReadKey();
                        break;

                    case 6:
                        if (ValidarDatos(estudiantes))
                        {
                            gestor.MostrarEstadisticas(estudiantes);
                        }
                        Console.ReadKey();
                        break;

                    case 0:
                        Console.WriteLine("Saliendo del sistema...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        Console.ReadKey();
                        break;
                }

            } while (opcion != 0);
        }

        static Estudiante[] CapturarEstudiantes()
        {
            int cantidad;
            do
            {
                Console.Write("¿Cuántos estudiantes desea registrar? (mínimo 2): ");
            } while (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad < 2);

            Estudiante[] lista = new Estudiante[cantidad];
            for (int i = 0; i < cantidad; i++)
            {
                Console.Write($"Nombre del estudiante #{i + 1}: ");
                string nombre = Console.ReadLine();
                while (string.IsNullOrWhiteSpace(nombre))
                {
                    Console.Write("El nombre no puede estar vacío. Ingrese nuevamente: ");
                    nombre = Console.ReadLine();
                }

                double cal;
                do
                {
                    Console.Write($"Calificación de {nombre} (0 - 100): ");
                } while (!double.TryParse(Console.ReadLine(), out cal) || cal < 0 || cal > 100);

                lista[i] = new Estudiante(nombre.Trim(), cal);
            }
            return lista;
        }

        static Estudiante[] GenerarAleatorios(int cantidad)
        {
            string[] nombres = { "Ana López", "Carlos Ruiz", "María Gómez", "Luis Pérez", "Sofía Díaz",
                                 "Jorge Mora", "Elena Cruz", "Pedro Soto", "Lucía Vega", "Diego Silva" };
            Random rnd = new Random();
            Estudiante[] lista = new Estudiante[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                double cal = Math.Round(rnd.NextDouble() * 40 + 60, 2); // Entre 60 y 100
                lista[i] = new Estudiante(nombres[i % nombres.Length], cal);
            }
            return lista;
        }

        static bool ValidarDatos(Estudiante[] lista)
        {
            if (lista == null || lista.Length == 0)
            {
                Console.WriteLine("Primero debe capturar o generar los datos (Opción 1 o 2).");
                return false;
            }
            return true;
        }

        static Estudiante[] ClonarArreglo(Estudiante[] origen)
        {
            Estudiante[] copia = new Estudiante[origen.Length];
            for (int i = 0; i < origen.Length; i++)
            {
                copia[i] = new Estudiante(origen[i].Nombre, origen[i].Calificacion);
            }
            return copia;
        }
    }
}
