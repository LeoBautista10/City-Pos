using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit.apis.ConektaTarjeta;
using ITNS.ERP.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit.ConektaTarjeta
{
    public class CKCard_PaymentsReceivedVM
    {
        public string NumeroOrden { get; set; }
        public string CheckoutId { get; set; }
        public decimal Monto { get; set; }
        public string FechaCreacion { get; set; }
        public string FechaVencim { get; set; }
        public ConektaEstatusOrdenPagoTarjeta Estatus { get; set; }
        public string NombreCliente { get; set; }

        public string FechaAplicacion { get; set; }
        public string NombreTarjeta { get; set; }
        public int? MesExpiracionTarjeta { get; set; }
        public string FechaExpiracionTarjeta { get; set; }
        public int? UltimosDigitosTarjeta { get; set; }


        public int CreditoId { get; set; }

        public CKCard_PaymentsReceivedVM( ){ }
        public CKCard_PaymentsReceivedVM(Cre_ConektaTarjetaOrdenDePago CKTarjeta)
        {
            this.CreditoId = CKTarjeta.CreditoId_FK;
            this.NumeroOrden = CKTarjeta.NumeroOrden;
            this.CheckoutId = CKTarjeta.CheckoutId;
            this.Monto = CKTarjeta.Monto;
            this.FechaCreacion = Utilities.DateFormatViews(CKTarjeta.Created_Date);
            this.FechaVencim = CKTarjeta.FechaVencim.HasValue? Utilities.DateFormatViews(CKTarjeta.FechaVencim.Value): string.Empty;
            this.Estatus = CKTarjeta.Estatus;
            this.NombreCliente = CKTarjeta.Credito.Cliente.NombreCompleto;

            this.FechaAplicacion = CKTarjeta.FechaAplicacion.HasValue ? Utilities.DateFormatViews(CKTarjeta.FechaAplicacion.Value) : string.Empty;
            this.NombreTarjeta = CKTarjeta.NombreTarjeta;

            this.FechaExpiracionTarjeta = CKTarjeta.MesExpiracionTarjeta.HasValue ?
                $"{CKTarjeta.MesExpiracionTarjeta}/{CKTarjeta.AnioExpiracionTarjeta }":string.Empty;

            this.UltimosDigitosTarjeta = CKTarjeta.UltimosDigitosTarjeta;
        }
    }
}