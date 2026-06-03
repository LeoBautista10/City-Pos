using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ConektaTarjeta
{
    public class CKCard_GetReferenceVM
    {
        public string Referencia { get; set; }
        public DateTime? FechaVencim { get; set; }
        public string CustomerId { get; set; }
        public string Banco { get; set; }
        public CKCard_GetReferenceVM() { }
        //public CKCard_GetReferenceVM(CKEfec_ResponsePayRecurringCustomerVM CKEReference)
        //{
        //    var PaymentSources = CKEReference.payment_sources.data.FirstOrDefault();
        //    this.Referencia = PaymentSources.reference;
        //    this.FechaVencim = Utilities.UnixTimeStampToDateTime(PaymentSources.expires_at);
        //    this.CustomerId = PaymentSources.parent_id;
        //    this.BBVAConvenio = PaymentSources?.agreements?.FirstOrDefault()?.agreement;
        //}
    }
}
