using System;

namespace Programa03_NumerosQuicksort
{
    public class OrdenadorQuicksort
    {
        public int Comparaciones { get; private set; }
        public int LlamadasRecursivas { get; private set; }

        public void Ordenar(int[] arreglo)
        {
            Comparaciones = 0;
            LlamadasRecursivas = 0;
            if (arreglo == null || arreglo.Length <= 1) return;

            QuickSortRecursivo(arreglo, 0, arreglo.Length - 1);
        }

        // Método recursivo Divide y Vencerás
        private void QuickSortRecursivo(int[] arr, int izquierda, int derecha)
        {
            LlamadasRecursivas++;

            if (izquierda < derecha)
            {
                // Se obtiene el índice de partición donde el pivote queda en su lugar definitivo
                int indicePivote = Particionar(arr, izquierda, derecha);

                // Ordenar subarreglo izquierdo (menores al pivote)
                QuickSortRecursivo(arr, izquierda, indicePivote - 1);

                // Ordenar subarreglo derecho (mayores al pivote)
                QuickSortRecursivo(arr, indicePivote + 1, derecha);
            }
        }

        // Partición de Lomuto: toma el último elemento como pivote
        private int Particionar(int[] arr, int izquierda, int derecha)
        {
            int pivote = arr[derecha];
            int i = izquierda - 1;

            for (int j = izquierda; j < derecha; j++)
            {
                Comparaciones++;
                if (arr[j] <= pivote)
                {
                    i++;
                    Intercambiar(arr, i, j);
                }
            }

            Intercambiar(arr, i + 1, derecha);
            return i + 1;
        }

        private void Intercambiar(int[] arr, int a, int b)
        {
            int temp = arr[a];
            arr[a] = arr[b];
            arr[b] = temp;
        }

        public void MostrarArreglo(int[] arr, string titulo)
        {
            Console.WriteLine($"\n--- {titulo} ---");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write($"{arr[i],5}");
                if ((i + 1) % 10 == 0) Console.WriteLine();
            }
            Console.WriteLine();
        }
    }
}
