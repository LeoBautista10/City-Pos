using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class SA_POSCreditPayJoy:CommonTableTracking
    {
        public SA_POSCreditPayJoy()
        {
            
        }
        public int SA_POSId_FK { get; set; }
        public string Folio { get; set; }
        public decimal DownPaymentAmount { get; set; }
        public decimal WeeklyAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public int WeeksToSettlePayment { get; set; }
        public string TAG { get; set; }
        public string IMEI { get; set; }
        public string IMEI2 { get; set; }
        public string PhoneNumber { get; set; }
        
        public decimal? OrdinaryFixedAnnualRate { get; set; }
        public decimal? CreaditAmount { get; set; }
        public decimal? TotalAmaountToPay { get; set; }

        public virtual SA_POS SA_POS { get; set; }
        
    }
}
