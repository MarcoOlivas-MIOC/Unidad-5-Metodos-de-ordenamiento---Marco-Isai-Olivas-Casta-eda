using System;

namespace Programa04_RankingQuicksort
{
    class Program
    {
        static void Main(string[] args)
        {
            GestorRanking gestor = new GestorRanking();
            Participante[] participantes = CargarParticipantesEjemplo();
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("=========================================================");
                Console.WriteLine(" PROGRAMA 4: RANKING DEPORTIVO CON QUICKSORT");
                Console.WriteLine("=========================================================");
                Console.WriteLine("1. Mostrar lista actual de participantes");
                Console.WriteLine("2. Capturar nuevos participantes y puntajes");
                Console.WriteLine("3. Generar Ranking Oficial (Ordenar de mayor a menor)");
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
                        gestor.MostrarTablaPosiciones(participantes, false);
                        Console.ReadKey();
                        break;

                    case 2:
                        participantes = CapturarParticipantes();
                        Console.WriteLine("Participantes registrados.");
                        Console.ReadKey();
                        break;

                    case 3:
                        gestor.MostrarTablaPosiciones(participantes, false);
                        gestor.OrdenarRankingDescendente(participantes);
                        gestor.MostrarTablaPosiciones(participantes, true);
                        Console.WriteLine($"\nComparaciones realizadas: {gestor.Comparaciones}");
                        Console.WriteLine($"Intercambios realizados : {gestor.Intercambios}");
                        Console.ReadKey();
                        break;

                    case 0:
                        Console.WriteLine("Cerrando programa...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        Console.ReadKey();
                        break;
                }

            } while (opcion != 0);
        }

        static Participante[] CargarParticipantesEjemplo()
        {
            return new Participante[]
            {
                new Participante("Equipo Halcones", 420),
                new Participante("Atleta Ramírez", 890),
                new Participante("Club Centauros", 650),
                new Participante("Deportista Méndez", 950),
                new Participante("Escuadra Titanes", 710),
                new Participante("Corredor Vargas", 530),
                new Participante("Team Águilas", 890),
                new Participante("Atleta Morales", 615)
            };
        }

        static Participante[] CapturarParticipantes()
        {
            int cantidad;
            do
            {
                Console.Write("Cantidad de participantes (mínimo 2): ");
            } while (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad < 2);

            Participante[] lista = new Participante[cantidad];
            for (int i = 0; i < cantidad; i++)
            {
                Console.Write($"Nombre del participante #{i + 1}: ");
                string nombre = Console.ReadLine();
                while (string.IsNullOrWhiteSpace(nombre))
                {
                    Console.Write("Nombre requerido: ");
                    nombre = Console.ReadLine();
                }

                int puntaje;
                do
                {
                    Console.Write($"Puntaje obtenido por {nombre} (>= 0): ");
                } while (!int.TryParse(Console.ReadLine(), out puntaje) || puntaje < 0);

                lista[i] = new Participante(nombre.Trim(), puntaje);
            }
            return lista;
        }
    }
}
