

namespace ITNS.ERP.Model
{
   public class SA_POSPaymentsMethodExtraInfo : CommonTableTracking
    {

        public int SA_POSPaymentsMethodId_FK { get; set; }
       
        public string Referencia { get; set; }
        public string Folio { get; set; }
        public string UrlBarcode { get; set; }
        public string UrlPdf { get; set; }

        public virtual SA_POSPaymentsMethod SA_POSPaymentsMethod { get; set; }
    }
}
