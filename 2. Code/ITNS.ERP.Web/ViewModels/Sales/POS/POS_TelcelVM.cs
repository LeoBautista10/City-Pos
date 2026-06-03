using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POS
{
    public class POS_TelcelVM : POSCreditPayJoyVM
    {
    
        public POS_TelcelVM(Model.SA_POSCreditPayJoy pj)
        {

            this.SA_POSId = pj.SA_POSId_FK;
            this.Folio = pj.Folio;
            this.DownPaymentAmount = pj.DownPaymentAmount;
            this.WeeklyAmount = pj.WeeklyAmount;
            this.TotalAmount = pj.TotalAmount;
            this.WeeksToSettlePayment = pj.WeeksToSettlePayment;
            this.TAG = pj.TAG;
            this.IMEI = pj.IMEI;

            this.PhoneNumber = pj.SA_POS.Prospect?.PhoneNumber;
            this.Email = pj.SA_POS.Prospect?.Email;
            this.ProspectName = pj.SA_POS.Prospect?.Name;
            this.PhoneNumber_Chip = pj.PhoneNumber;

        }
        public POS_TelcelVM() { }
    }
}