using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
     public class CreAmortizacion : CommonTableTrackingWithId
    {
        public CreAmortizacion()
        {
            this.PagosAmortizacion = new HashSet<CrePagoAmortizacion>();
        }

        public int? Idx { get; set; }
        public DateTime? FechaVencimientoOriginal { get; set; }
        public DateTime FechaVencim { get; set; }
        public decimal MontoTotal { get; set; }
        public decimal Capital { get; set; }
        public decimal Intereses { get; set; }
        public bool Activo { get; set; }
        public DateTime? FechaPago { get; set; }
        public decimal SaldoPendienteCapital { get; set; }
        public decimal SaldoPendienteIntereses { get; set; }

        public int CreditoId_FK { get; set; }
        public virtual CreCredito Credito { get; set; }

        public virtual ICollection<CrePagoAmortizacion> PagosAmortizacion { get; set; }
    }

}
