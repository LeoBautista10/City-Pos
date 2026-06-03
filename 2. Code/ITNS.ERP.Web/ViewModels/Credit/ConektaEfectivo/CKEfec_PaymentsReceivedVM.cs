using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit.apis.ConektaEfectivo;
using ITNS.ERP.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit.ConektaEfectivo
{
    public class CKEfec_PaymentsReceivedVM
    {
        public string NumeroOrden { get; set; }
        public string Referencia { get; set; }
        public decimal Monto { get; set; }
        public string FechaCreacion { get; set; }
        public string FechaVencim { get; set; }
        public ConektaEstatusOrdenPagoEfectivo Estatus { get; set; }
        public  string NombreCliente { get; set; }

        public int CreditoId { get; set; }
        public CKEfec_PaymentsReceivedVM(Cre_ConektaEfectivoOrdenDePago  CKEfectivo)
        {
            this.CreditoId = CKEfectivo.CreditoId_FK;
            this.NumeroOrden = CKEfectivo.NumeroOrden;
            this.Referencia = CKEfectivo.Referencia;
            this.Monto = CKEfectivo.Monto;
            this.FechaCreacion = Utilities.DateFormatViews(CKEfectivo.Created_Date);
            this.FechaVencim = Utilities.DateFormatViews(CKEfectivo.FechaVencim);
            this.Estatus = CKEfectivo.Estatus;
            this.NombreCliente = CKEfectivo.Credito.Cliente.NombreCompleto;

        }
    }
}