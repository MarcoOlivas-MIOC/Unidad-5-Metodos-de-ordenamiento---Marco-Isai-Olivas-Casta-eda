using System;

namespace Programa02_InventarioBurbuja
{
    class Program
    {
        static void Main(string[] args)
        {
            InventarioBurbuja gestor = new InventarioBurbuja();
            Producto[] inventario = CargarInventarioInicial();
            bool estaOrdenado = false;
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("=========================================================");
                Console.WriteLine(" PROGRAMA 2: INVENTARIO POR PRECIO (MÉTODO BURBUJA)");
                Console.WriteLine("=========================================================");
                Console.WriteLine("1. Mostrar inventario actual");
                Console.WriteLine("2. Capturar nuevo inventario (mínimo 10 productos)");
                Console.WriteLine("3. Ordenar inventario por precio (Ascendente)");
                Console.WriteLine("4. Consultar producto más barato y más caro");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Opción inválida.");
                    Console.ReadKey();
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        gestor.MostrarInventario(inventario, estaOrdenado ? "INVENTARIO ORDENADO" : "INVENTARIO ORIGINAL");
                        Console.ReadKey();
                        break;

                    case 2:
                        inventario = CapturarProductos();
                        estaOrdenado = false;
                        Console.WriteLine("Inventario registrado correctamente.");
                        Console.ReadKey();
                        break;

                    case 3:
                        gestor.MostrarInventario(inventario, "ANTES DE ORDENAR");
                        gestor.OrdenarPorPrecioAscendente(inventario);
                        estaOrdenado = true;
                        gestor.MostrarInventario(inventario, "DESPUÉS DE ORDENAR POR PRECIO");
                        Console.WriteLine($"\nComparaciones: {gestor.Comparaciones} | Intercambios: {gestor.Intercambios}");
                        Console.ReadKey();
                        break;

                    case 4:
                        if (!estaOrdenado)
                        {
                            Console.WriteLine("Ordenando inventario primero para ubicar los extremos...");
                            gestor.OrdenarPorPrecioAscendente(inventario);
                            estaOrdenado = true;
                        }
                        gestor.MostrarExtremos(inventario);
                        Console.ReadKey();
                        break;

                    case 0:
                        Console.WriteLine("Finalizando programa...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        Console.ReadKey();
                        break;
                }

            } while (opcion != 0);
        }

        static Producto[] CargarInventarioInicial()
        {
            return new Producto[]
            {
                new Producto(101, "Teclado Mecánico RGB", 1250.50),
                new Producto(102, "Mouse Inalámbrico", 450.00),
                new Producto(103, "Monitor 24 Pulgadas", 3299.99),
                new Producto(104, "Memoria USB 64GB", 185.00),
                new Producto(105, "Audífonos Gamer", 890.00),
                new Producto(106, "Silla Ergonómica", 4150.00),
                new Producto(107, "Webcam Full HD", 720.50),
                new Producto(108, "Disco SSD 1TB", 1480.00),
                new Producto(109, "Alfombrilla XL", 260.00),
                new Producto(110, "Hub USB-C 7 en 1", 640.00)
            };
        }

        static Producto[] CapturarProductos()
        {
            int cantidad;
            do
            {
                Console.Write("Ingrese la cantidad de productos (mínimo 10): ");
            } while (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad < 10);

            Producto[] lista = new Producto[cantidad];
            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"\nProducto #{i + 1}:");
                Console.Write("Nombre: ");
                string nombre = Console.ReadLine();
                while (string.IsNullOrWhiteSpace(nombre))
                {
                    Console.Write("Nombre inválido. Intente de nuevo: ");
                    nombre = Console.ReadLine();
                }

                double precio;
                do
                {
                    Console.Write("Precio ($): ");
                } while (!double.TryParse(Console.ReadLine(), out precio) || precio <= 0);

                lista[i] = new Producto(100 + i + 1, nombre.Trim(), precio);
            }
            return lista;
        }
    }
}
