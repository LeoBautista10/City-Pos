using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.NC.CKPaymentCard
{
    public class CKPaymentCardVM 
    {
        public int CreditoId { get; set; }
        public string NombreCliente { get; set; }
        public string Equipo { get; set; }
        public decimal Monto { get; set; }
        public CKPaymentCardVM( ){ }
        public CKPaymentCardVM(CreCredito Credito)
        {
            var Dispositivos = Credito.Dispositivos?.FirstOrDefault();
            var Amortizacion = Credito.Amortizaciones.FirstOrDefault(x => x.Activo);

            this.CreditoId = Credito.Id;
            this.NombreCliente = Credito.Cliente.NombreCompleto;
            this.Equipo = $"{Dispositivos.CelMarca} / {Dispositivos.CelModelo}";
            this.Monto = Amortizacion.SaldoPendienteCapital +Amortizacion.SaldoPendienteIntereses;
        }

    }
}