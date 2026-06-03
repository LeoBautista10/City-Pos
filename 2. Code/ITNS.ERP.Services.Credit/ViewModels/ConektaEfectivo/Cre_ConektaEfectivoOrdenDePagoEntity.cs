using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit.apis.ConektaEfectivo;
using ITNS.ERP.Services.Credit.Helpers;
using ITNS.ERP.Services.Credit.ViewModels.Conekta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ConektaEfectivo
{
    public static class Cre_ConektaEfectivoOrdenDePagoEntity
    {
        //public static void AddOrdenDePago(this Cre_ConektaEfectivoOrdenDePago OrdenPago, CKEfec_ResponsePayRecurringCustomerVM ResponseOrder, int CreditoId, int UserId, bool Create)
        //{
        //    OrdenPago.NumeroOrden = ResponseOrder.Charges.Data.FirstOrDefault().order_id;
        //    OrdenPago.Referencia = ResponseOrder.Charges.Data.FirstOrDefault().payment_method.Reference;
        //    OrdenPago.Monto = ResponseOrder.Amount / 100m;
        //    OrdenPago.FechaVencim = Utilities.UnixTimeStampToDateTime(ResponseOrder.Charges.Data.FirstOrDefault().payment_method.expires_at);
        //    OrdenPago.CreditoId_FK = CreditoId;
        //    OrdenPago.Estatus = ConektaEstatusOrdenPagoEfectivo.Activa;

        //    if (Create)
        //    {
        //        OrdenPago.Created_User = UserId;
        //        OrdenPago.Created_Date = DateTime.Now;
        //    }
        //    else
        //    {
        //        OrdenPago.Modified_User = UserId;
        //        OrdenPago.Modified_Date = DateTime.Now;
        //    }

        //}

    }
}
