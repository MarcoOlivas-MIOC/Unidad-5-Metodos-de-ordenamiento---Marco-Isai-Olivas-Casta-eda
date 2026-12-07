using System;

namespace Programa08_VentasRadix
{
    public class Venta
    {
        // Clave numérica no negativa requerida por Radix Sort
        public int Folio { get; set; }
        public string Descripcion { get; set; }
        public double Monto { get; set; }

        public Venta(int folio, string descripcion, double monto)
        {
            Folio = folio;
            Descripcion = descripcion;
            Monto = monto;
        }

        public override string ToString()
        {
            return $"Folio: {Folio:D5} | Concepto: {Descripcion,-24} | Total: ${Monto,8:F2}";
        }
    }
}
