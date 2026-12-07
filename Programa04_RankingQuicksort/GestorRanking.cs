using System;

namespace Programa04_RankingQuicksort
{
    public class GestorRanking
    {
        public int Comparaciones { get; private set; }
        public int Intercambios { get; private set; }

        // Ordena de mayor a menor (Descendente) usando Quicksort
        public void OrdenarRankingDescendente(Participante[] lista)
        {
            Comparaciones = 0;
            Intercambios = 0;
            if (lista == null || lista.Length <= 1) return;

            QuickSortDesc(lista, 0, lista.Length - 1);
        }

        private void QuickSortDesc(Participante[] arr, int inicio, int fin)
        {
            if (inicio < fin)
            {
                int pivoteIdx = ParticionarDesc(arr, inicio, fin);
                QuickSortDesc(arr, inicio, pivoteIdx - 1);
                QuickSortDesc(arr, pivoteIdx + 1, fin);
            }
        }

        private int ParticionarDesc(Participante[] arr, int inicio, int fin)
        {
            int pivotePuntaje = arr[fin].Puntaje;
            int i = inicio - 1;

            for (int j = inicio; j < fin; j++)
            {
                Comparaciones++;
                // Para ordenar de mayor a menor, colocamos puntajes mayores o iguales a la izquierda
                if (arr[j].Puntaje >= pivotePuntaje)
                {
                    i++;
                    Intercambiar(arr, i, j);
                }
            }

            Intercambiar(arr, i + 1, fin);
            return i + 1;
        }

        private void Intercambiar(Participante[] arr, int a, int b)
        {
            if (a != b)
            {
                Participante temp = arr[a];
                arr[a] = arr[b];
                arr[b] = temp;
                Intercambios++;
            }
        }

        public void MostrarTablaPosiciones(Participante[] lista, bool esRanking)
        {
            Console.WriteLine(esRanking ? "\n=== TABLA OFICIAL DE RANKING ===" : "\n--- LISTA DE PARTICIPANTES ---");
            for (int i = 0; i < lista.Length; i++)
            {
                string prefijo = esRanking ? $"Lugar #{i + 1,2} -> " : $"Reg.  #{i + 1,2} -> ";
                Console.WriteLine($"{prefijo}{lista[i]}");
            }
        }
    }
}
