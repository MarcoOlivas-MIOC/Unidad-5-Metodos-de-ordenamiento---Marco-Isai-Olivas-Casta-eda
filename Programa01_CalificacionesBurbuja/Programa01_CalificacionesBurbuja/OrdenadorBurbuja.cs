using System;

namespace Programa01_CalificacionesBurbuja
{
    public class OrdenadorBurbuja
    {
        public int Comparaciones { get; private set; }
        public int Intercambios { get; private set; }

        // Ordena el arreglo de estudiantes mediante el algoritmo Burbuja (Bubble Sort)
        public void Ordenar(Estudiante[] lista, bool ascendente)
        {
            Comparaciones = 0;
            Intercambios = 0;
            int n = lista.Length;

            // Ciclo externo para controlar las pasadas
            for (int i = 0; i < n - 1; i++)
            {
                bool huboIntercambio = false;

                // Ciclo interno para comparar elementos adyacentes
                for (int j = 0; j < n - 1 - i; j++)
                {
                    Comparaciones++;
                    bool condicion = ascendente
                        ? lista[j].Calificacion > lista[j + 1].Calificacion
                        : lista[j].Calificacion < lista[j + 1].Calificacion;

                    if (condicion)
                    {
                        // Intercambio de referencias de objetos Estudiante
                        Estudiante temp = lista[j];
                        lista[j] = lista[j + 1];
                        lista[j + 1] = temp;

                        Intercambios++;
                        huboIntercambio = true;
                    }
                }

                // Optimización: si no hubo intercambios en la pasada, ya está ordenado
                if (!huboIntercambio)
                    break;
            }
        }

        public void MostrarLista(Estudiante[] lista, string titulo)
        {
            Console.WriteLine($"\n--- {titulo} ---");
            if (lista == null || lista.Length == 0)
            {
                Console.WriteLine("No hay registros disponibles.");
                return;
            }

            for (int i = 0; i < lista.Length; i++)
            {
                Console.WriteLine($"{i + 1,2}. {lista[i]}");
            }
        }

        public void MostrarEstadisticas(Estudiante[] lista)
        {
            if (lista == null || lista.Length == 0) return;

            double suma = 0;
            double min = lista[0].Calificacion;
            double max = lista[0].Calificacion;

            for (int i = 0; i < lista.Length; i++)
            {
                double cal = lista[i].Calificacion;
                suma += cal;
                if (cal < min) min = cal;
                if (cal > max) max = cal;
            }

            double promedio = suma / lista.Length;
            Console.WriteLine("\n--- ESTADÍSTICAS DEL GRUPO ---");
            Console.WriteLine($"Total de alumnos : {lista.Length}");
            Console.WriteLine($"Promedio general : {promedio:F2}");
            Console.WriteLine($"Calificación más alta: {max:F2}");
            Console.WriteLine($"Calificación más baja: {min:F2}");
        }
    }
}
