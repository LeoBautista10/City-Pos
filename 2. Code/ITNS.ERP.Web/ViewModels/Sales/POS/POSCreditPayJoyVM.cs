using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POS
{
    public class POSCreditPayJoyVM: POSProspectsDataVM
    {
        public int? SA_POSId { get; set; }
        public string Folio { get; set; }
        public decimal? DownPaymentAmount { get; set; }
        public decimal? WeeklyAmount { get; set; }
        public decimal? TotalAmount { get; set; }
        public int? WeeksToSettlePayment { get; set; }
        public int? WeeksToSettlePaymentId { get; set; }
        public string TAG { get; set; }
        public string IMEI { get; set; }
        public string IMEI2 { get; set; }
        public string PhoneNumber_Chip { get; set; }
        public decimal? OrdinaryFixedAnnualRate { get; set; }
        public decimal? CreditAmount { get; set; }
        public decimal? TotalAmountToPay { get; set; }

        public POSCreditPayJoyVM(Model.SA_POSCreditPayJoy pj) {
            
            this.SA_POSId = pj.SA_POSId_FK;
            this.Folio = pj.Folio;
            this.DownPaymentAmount = pj.DownPaymentAmount;
            this.WeeklyAmount = pj.WeeklyAmount;
            this.TotalAmount = pj.TotalAmount;
            this.WeeksToSettlePayment = pj.WeeksToSettlePayment;
            this.TAG = pj.TAG;
            this.IMEI = pj.IMEI;
            this.IMEI2 = pj.IMEI2;
            this.PhoneNumber_Chip = pj.PhoneNumber;

            this.PhoneNumber = pj.SA_POS.Prospect?.PhoneNumber;
            this.Email = pj.SA_POS.Prospect?.Email;
            this.ProspectName = pj.SA_POS.Prospect?.Name;
            this.PostalCode = pj.SA_POS.Prospect?.PostalCode;

      
            this.Street = pj.SA_POS.Prospect?.Street;
            this.Outdoor = pj.SA_POS.Prospect?.OutdoorNumber;
            this.Colony = pj.SA_POS.Prospect?.Colony;
            this.Cat_StateId = pj.SA_POS.Prospect?.City?.Cat_StateId_FK;
            this.Cat_CityId = pj.SA_POS.Prospect?.Cat_CityId_FK;


            this.OrdinaryFixedAnnualRate = pj.OrdinaryFixedAnnualRate;
            this.CreditAmount = pj.CreaditAmount;
            this.TotalAmountToPay = pj.TotalAmaountToPay;
    }
        public POSCreditPayJoyVM() { }

    }
}