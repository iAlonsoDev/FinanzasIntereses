using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanzasIntereses
{
    public class Movimiento
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Monto { get; set; }
        public string Tipo { get; set; }       // "APORTE" o "RETIRO"
        public string Descripcion { get; set; }
    }

    public class TasaEscalonada
    {
        public int Mes { get; set; }
        public decimal TasaAnual { get; set; }
    }

    public class ResultadoCalculo
    {
        public DateTime Fecha { get; set; }
        public int Dias { get; set; }
        public decimal SaldoAnterior { get; set; }
        public decimal TasaAplicada { get; set; }
        public decimal InteresGenerado { get; set; }
        public decimal Movimiento { get; set; }
        public decimal SaldoFinal { get; set; }
        public string Tipo { get; set; }  // "MOVIMIENTO" | "INTERES"
    }

}
