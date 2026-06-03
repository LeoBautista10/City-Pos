using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ReportsCredits
{
    public class RPaymentReceivedAdminByPeriodVM
    {
        public string Division { get; set; }
        public string Zona { get; set; }
        public string Estado { get; set; }
        public string Ciudad { get; set; }
        public string Plaza { get; set; }
        public string Sucursal { get; set; }
        public string NombreVendedor { get; set; }
        public int NumCredito { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string IMEI { get; set; }

        public string NombreCliente { get; set; }
        public DateTime? Fecha_Pago { get; set; }
        public decimal? Monto_Pago { get; set; }
        public string Canal_Pago { get; set; }

        public RPaymentReceivedAdminByPeriodVM(){ }
        public RPaymentReceivedAdminByPeriodVM(RPaymentReceivedAdminByPeriodVM PaymentReceived) 
        {
            this.Division = PaymentReceived.Division;
            this.Zona = PaymentReceived.Zona;
            this.Estado = PaymentReceived.Estado;
            this.Ciudad = PaymentReceived.Ciudad;
            this.Plaza = PaymentReceived.Plaza;
            this.Sucursal = PaymentReceived.Sucursal;
            this.NombreVendedor = PaymentReceived.NombreVendedor;
            this.NumCredito = PaymentReceived.NumCredito;
            this.Marca = PaymentReceived.Marca;
            this.Modelo = PaymentReceived.Modelo;
            this.IMEI = PaymentReceived.IMEI;

            this.NombreCliente = PaymentReceived.NombreCliente;
            this.Fecha_Pago = PaymentReceived.Fecha_Pago;
            this.Monto_Pago = PaymentReceived.Monto_Pago;
            this.Canal_Pago = PaymentReceived.Canal_Pago;
        }

    }
}
