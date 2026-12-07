using System;

namespace Programa02_InventarioBurbuja
{
    public class Producto
    {
        public int Codigo { get; set; }
        public string Nombre { get; set; }
        public double Precio { get; set; }

        public Producto(int codigo, string nombre, double precio)
        {
            Codigo = codigo;
            Nombre = nombre;
            Precio = precio;
        }

        public override string ToString()
        {
            return $"[{Codigo:D3}] {Nombre,-25} | Precio: ${Precio,8:F2}";
        }
    }
}
