using System;

namespace Programa07_IdentificacionRadix
{
    public class OrdenadorRadix
    {
        // Método principal de Radix Sort (LSD - Dígito Menos Significativo)
        public void Ordenar(int[] arreglo)
        {
            if (arreglo == null || arreglo.Length <= 1) return;

            // 1. Encontrar el número máximo para saber cuántos dígitos tiene el mayor elemento
            int maximo = ObtenerMaximo(arreglo);

            // 2. Procesar cada posición decimal:
            // exp = 1 -> Unidades
            // exp = 10 -> Decenas
            // exp = 100 -> Centenas, y así sucesivamente
            int pasada = 1;
            for (int exp = 1; maximo / exp > 0; exp *= 10)
            {
                OrdenarPorDigito(arreglo, exp);
                MostrarPasada(arreglo, pasada, exp);
                pasada++;
            }
        }

        private int ObtenerMaximo(int[] arr)
        {
            int max = arr[0];
            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] > max)
                    max = arr[i];
            }
            return max;
        }

        // Ordenamiento por distribución (Counting Sort estable) según el dígito indicado por 'exp'
        private void OrdenarPorDigito(int[] arr, int exp)
        {
            int n = arr.Length;
            int[] salida = new int[n];      // Arreglo auxiliar para construir el orden de esta pasada
            int[] conteo = new int[10];     // Cubetas para dígitos del 0 al 9

            // Paso A: Contar cuántas veces aparece cada dígito (0..9) en la posición actual
            for (int i = 0; i < n; i++)
            {
                int digito = (arr[i] / exp) % 10;
                conteo[digito]++;
            }

            // Paso B: Convertir conteo en posiciones acumuladas para mantener estabilidad
            for (int i = 1; i < 10; i++)
            {
                conteo[i] += conteo[i - 1];
            }

            // Paso C: Distribuir elementos de derecha a izquierda en el arreglo auxiliar 'salida'
            for (int i = n - 1; i >= 0; i--)
            {
                int digito = (arr[i] / exp) % 10;
                salida[conteo[digito] - 1] = arr[i];
                conteo[digito]--;
            }

            // Paso D: Copiar el resultado parcial de vuelta al arreglo original
            for (int i = 0; i < n; i++)
            {
                arr[i] = salida[i];
            }
        }

        private void MostrarPasada(int[] arr, int numPasada, int exp)
        {
            string posicion = exp == 1 ? "Unidades" : exp == 10 ? "Decenas" : exp == 100 ? "Centenas" : $"10^{Math.Log10(exp)}";
            Console.WriteLine($"Pasada {numPasada} ({posicion}): [{string.Join(", ", arr)}]");
        }

        public void MostrarArreglo(int[] arr, string titulo)
        {
            Console.WriteLine($"\n--- {titulo} ---");
            Console.WriteLine(string.Join(", ", arr));
        }
    }
}
