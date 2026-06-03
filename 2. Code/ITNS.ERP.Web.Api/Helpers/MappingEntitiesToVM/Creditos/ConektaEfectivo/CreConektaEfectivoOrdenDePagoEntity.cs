using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit.apis.ConektaEfectivo;
using ITNS.ERP.Web.Api.ViewModels.Creditos.ConektaV2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Creditos.ConektaEfectivo
{
    public static class CreConektaEfectivoOrdenDePagoEntity
    {
        public static void EditOrdenDePagoEfectivo(this Cre_ConektaEfectivoOrdenDePago OrdenPago, ReponseWebHookCKVM ResponseOrder,
       int CreditoId, int UserId, bool Paid, ConektaEstatusOrdenPagoEfectivo Estatus)
        {
            OrdenPago.NumeroOrden = OrdenPago.NumeroOrden;
            OrdenPago.Referencia = OrdenPago.Referencia;
            OrdenPago.Monto = OrdenPago.Monto;
            OrdenPago.CreditoId_FK = OrdenPago.CreditoId_FK;
            OrdenPago.FechaVencim = OrdenPago.FechaVencim;

            OrdenPago.Estatus = Estatus;

            if (Paid)
            {
                OrdenPago.Estatus = Estatus;
            }


            OrdenPago.Modified_User = UserId;
            OrdenPago.Modified_Date = DateTime.Now;

        }

    }

}