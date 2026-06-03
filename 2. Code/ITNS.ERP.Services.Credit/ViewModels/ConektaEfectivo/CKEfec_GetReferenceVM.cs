using ITNS.ERP.Services.Credit.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ConektaEfectivo
{
    public class CKEfec_GetReferenceVM
    {
        public string Referencia { get; set; }
        public DateTime? FechaVencim { get; set; }
        public string CustomerId { get; set; }
        public string BBVAConvenio { get; set; }
        public CKEfec_GetReferenceVM(){ }
        public CKEfec_GetReferenceVM(CKEfec_ResponsePayRecurringCustomerVM CKEReference)
        {
            var PaymentSources = CKEReference.payment_sources.data.FirstOrDefault();
            this.Referencia = PaymentSources.reference;
            this.FechaVencim = Utilities.UnixTimeStampToDateTime(PaymentSources.expires_at);
            this.CustomerId = PaymentSources.parent_id;
            this.BBVAConvenio = PaymentSources?.agreements?.FirstOrDefault()?.agreement;
        }
    }
}
