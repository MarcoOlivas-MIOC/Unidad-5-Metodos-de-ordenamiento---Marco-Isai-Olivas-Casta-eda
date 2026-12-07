using System;

namespace Programa02_InventarioBurbuja
{
    public class InventarioBurbuja
    {
        public int Comparaciones { get; private set; }
        public int Intercambios { get; private set; }

        // Ordena los productos ascendentemente por precio usando Burbuja
        public void OrdenarPorPrecioAscendente(Producto[] productos)
        {
            Comparaciones = 0;
            Intercambios = 0;
            int n = productos.Length;

            for (int i = 0; i < n - 1; i++)
            {
                bool intercambio = false;
                for (int j = 0; j < n - 1 - i; j++)
                {
                    Comparaciones++;
                    if (productos[j].Precio > productos[j + 1].Precio)
                    {
                        // Se intercambia el objeto completo para conservar la asociación nombre-precio
                        Producto aux = productos[j];
                        productos[j] = productos[j + 1];
                        productos[j + 1] = aux;

                        Intercambios++;
                        intercambio = true;
                    }
                }
                if (!intercambio) break;
            }
        }

        public void MostrarInventario(Producto[] productos, string encabezado)
        {
            Console.WriteLine($"\n--- {encabezado} ---");
            for (int i = 0; i < productos.Length; i++)
            {
                Console.WriteLine($"{i + 1,2}. {productos[i]}");
            }
        }

        // Obtiene el producto más barato y el más caro tras ordenar ascendentemente
        public void MostrarExtremos(Producto[] productosOrdenados)
        {
            if (productosOrdenados == null || productosOrdenados.Length == 0) return;

            Producto masBarato = productosOrdenados[0];
            Producto masCaro = productosOrdenados[productosOrdenados.Length - 1];

            Console.WriteLine("\n--- PRODUCTOS EXTREMOS DEL INVENTARIO ---");
            Console.WriteLine($"Producto más barato : {masBarato}");
            Console.WriteLine($"Producto más caro   : {masCaro}");
        }
    }
}
