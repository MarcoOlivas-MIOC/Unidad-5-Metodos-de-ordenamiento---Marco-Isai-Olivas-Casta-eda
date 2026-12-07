using System;

namespace Programa08_VentasRadix
{
    class Program
    {
        static void Main(string[] args)
        {
            RadixVentas radix = new RadixVentas();
            Venta[] ventas = GenerarVentasAleatorias(10);
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("=========================================================");
                Console.WriteLine(" PROGRAMA 8: REGISTROS DE VENTAS POR FOLIO (RADIX SORT)");
                Console.WriteLine("=========================================================");
                Console.WriteLine("1. Generar ventas con folios aleatorios");
                Console.WriteLine("2. Capturar ventas manualmente");
                Console.WriteLine("3. Mostrar registro actual de ventas");
                Console.WriteLine("4. Ordenar ventas por Folio (Radix Sort)");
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
                        ventas = GenerarVentasAleatorias(10);
                        radix.MostrarVentas(ventas, "VENTAS GENERADAS");
                        Console.ReadKey();
                        break;

                    case 2:
                        ventas = CapturarVentas();
                        Console.WriteLine("Ventas registradas exitosamente.");
                        Console.ReadKey();
                        break;

                    case 3:
                        radix.MostrarVentas(ventas, "LISTA ACTUAL DE VENTAS");
                        Console.ReadKey();
                        break;

                    case 4:
                        radix.MostrarVentas(ventas, "VENTAS ANTES DE ORDENAR");
                        radix.OrdenarPorFolio(ventas);
                        radix.MostrarVentas(ventas, "VENTAS ORDENADAS POR FOLIO (RADIX SORT)");
                        Console.ReadKey();
                        break;

                    case 0:
                        Console.WriteLine("Finalizando...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        Console.ReadKey();
                        break;
                }

            } while (opcion != 0);
        }

        static Venta[] GenerarVentasAleatorias(int cantidad)
        {
            string[] conceptos = { "Laptop Empresarial", "Impresora Láser", "Licencia Office", "Router Wi-Fi 6",
                                   "Cable HDMI 4K", "Monitor Curvo", "Teclado Ergonómico", "Disco Externo 2TB",
                                   "Cámara Seguridad", "Regulador Voltaje" };
            Random rnd = new Random();
            Venta[] lista = new Venta[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                int folio = rnd.Next(100, 99999);
                double monto = Math.Round(rnd.NextDouble() * 5000 + 150, 2);
                lista[i] = new Venta(folio, conceptos[i % conceptos.Length], monto);
            }
            return lista;
        }

        static Venta[] CapturarVentas()
        {
            int n;
            do
            {
                Console.Write("Cantidad de ventas a registrar (mínimo 2): ");
            } while (!int.TryParse(Console.ReadLine(), out n) || n < 2);

            Venta[] lista = new Venta[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nVenta #{i + 1}:");
                int folio;
                do
                {
                    Console.Write("Folio numérico (entero positivo > 0): ");
                } while (!int.TryParse(Console.ReadLine(), out folio) || folio <= 0);

                Console.Write("Descripción del artículo/venta: ");
                string desc = Console.ReadLine();
                while (string.IsNullOrWhiteSpace(desc))
                {
                    Console.Write("Descripción requerida: ");
                    desc = Console.ReadLine();
                }

                double monto;
                do
                {
                    Console.Write("Monto de venta ($): ");
                } while (!double.TryParse(Console.ReadLine(), out monto) || monto <= 0);

                lista[i] = new Venta(folio, desc.Trim(), monto);
            }
            return lista;
        }
    }
}
