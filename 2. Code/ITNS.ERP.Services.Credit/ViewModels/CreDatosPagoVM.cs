using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels
{
    public class CreDatosPagoVM
    {
        public DateTime FechaPago { get; set; }
        public decimal MontoPago { get; set; }
        public int AmortizacionId { get; set; }
        public int TablaPagosId_FK { get; set; }
        public int UserId { get; set; }
        public int CanalPago { get; set; }
        public int CoberturaPago { get; set; }
    }
}
