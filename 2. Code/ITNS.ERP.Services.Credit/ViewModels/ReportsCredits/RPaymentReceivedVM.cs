using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ReportsCredits
{
    public class RPaymentReceivedVM
    {
        public int Cre_CreditoId { get; set; }
        public string FechaActivacionCredito { get; set; }
        public string NombreVendedor { get; set; }
        public string NombreCliente { get; set; }
        public string FechaPago { get; set; }
        public int AmortizacionId { get; set; }
        public string MontoPago { get; set; }
        public int Cre_PagosId { get; set; }
        public string CanalPago { get; set; }
        public RPaymentReceivedVM() { }
        public RPaymentReceivedVM(RPaymentReceivedVM rpr)
        {
            Cre_CreditoId = rpr.Cre_CreditoId;
            FechaActivacionCredito = rpr.FechaActivacionCredito;
            NombreVendedor = rpr.NombreVendedor;
            this.NombreCliente = rpr.NombreCliente;
            FechaPago = rpr.FechaPago;
            AmortizacionId = rpr.AmortizacionId;
            MontoPago = rpr.MontoPago;
        }
    }
   
}
