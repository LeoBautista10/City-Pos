using ITNS.ERP.Model.Credit.apis.ConektaEfectivo;
using ITNS.ERP.Services.Credit.ViewModels.ConektaEfectivo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.ConektaEfectivo
{
    public static class Cre_ConektaEfectivoReferenciasEntity
    {
        public static void AddReferencia(this Cre_ConektaEfectivoReferencias CKEReferencia,
            int CreditoId, CKEfec_ResponsePayRecurringCustomerVM ReponseRecurringCustomer, int UserId)
        {
            var PaymentSources = ReponseRecurringCustomer.payment_sources.data.FirstOrDefault();
            CKEReferencia.CreditoId_FK = CreditoId;
            CKEReferencia.Referencia = PaymentSources.reference;
            CKEReferencia.FechaVencim = Utilities.UnixTimeStampToDateTime(PaymentSources.expires_at);
            CKEReferencia.CustomerId = PaymentSources.parent_id;
            CKEReferencia.Activa = true;
            CKEReferencia.BBVAConvenio = PaymentSources.agreements.FirstOrDefault().agreement;

            CKEReferencia.Created_Date = DateTime.Now;
            CKEReferencia.Created_User = UserId;
        }
    }
}
