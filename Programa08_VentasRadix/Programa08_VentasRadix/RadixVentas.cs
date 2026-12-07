using System;

namespace Programa08_VentasRadix
{
    public class RadixVentas
    {
        // Ordena registros de Venta utilizando el Folio numérico como clave de distribución
        public void OrdenarPorFolio(Venta[] ventas)
        {
            if (ventas == null || ventas.Length <= 1) return;

            int maxFolio = ObtenerFolioMaximo(ventas);

            // Iterar por unidades (1), decenas (10), centenas (100), etc.
            for (int exp = 1; maxFolio / exp > 0; exp *= 10)
            {
                DistribuirPorDigito(ventas, exp);
            }
        }

        private int ObtenerFolioMaximo(Venta[] ventas)
        {
            int max = ventas[0].Folio;
            for (int i = 1; i < ventas.Length; i++)
            {
                if (ventas[i].Folio > max)
                    max = ventas[i].Folio;
            }
            return max;
        }

        private void DistribuirPorDigito(Venta[] ventas, int exp)
        {
            int n = ventas.Length;
            Venta[] salida = new Venta[n];
            int[] conteo = new int[10];

            // Contar frecuencia de dígitos del Folio
            for (int i = 0; i < n; i++)
            {
                int digito = (ventas[i].Folio / exp) % 10;
                conteo[digito]++;
            }

            // Posiciones acumuladas
            for (int i = 1; i < 10; i++)
            {
                conteo[i] += conteo[i - 1];
            }

            // Reubicar el objeto Venta completo para conservar la asociación Folio-Descripción-Monto
            for (int i = n - 1; i >= 0; i--)
            {
                int digito = (ventas[i].Folio / exp) % 10;
                salida[conteo[digito] - 1] = ventas[i];
                conteo[digito]--;
            }

            // Copiar arreglo ordenado parcial al arreglo principal
            for (int i = 0; i < n; i++)
            {
                ventas[i] = salida[i];
            }
        }

        public void MostrarVentas(Venta[] ventas, string titulo)
        {
            Console.WriteLine($"\n--- {titulo} ---");
            for (int i = 0; i < ventas.Length; i++)
            {
                Console.WriteLine($"{i + 1,2}. {ventas[i]}");
            }
        }
    }
}
