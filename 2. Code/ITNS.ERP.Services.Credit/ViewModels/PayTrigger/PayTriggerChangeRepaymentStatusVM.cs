using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.PayTrigger
{

    public class PayTriggerChangeRepaymentParamsVM
    {

        public PayTriggerChangeRepaymentParamsVM() { }
        public PayTriggerChangeRepaymentParamsVM(string imei, decimal nextRepayAmount, decimal paidAmount, int currentTerm,decimal totalAmount, 
                                                 DateTime nextRepayTime, string phoneNumber, int totalTerm,int? userId,string orderNum)
        {
            this.imei = imei;
            this.paidAmount = paidAmount;
            this.totalAmount = totalAmount;
            this.nextRePayAmount = nextRepayAmount;
            this.currenTerm = currentTerm;
            this.totalTerm = totalTerm;
            this.phoneNumber = phoneNumber;
            this.orderNum = orderNum;
            this.nextRepayTime = nextRepayTime;
            this.UserId = userId;
        }
        public string imei { get; set; }
        public decimal paidAmount { get; set; }
        public decimal totalAmount { get; set; }
        public decimal nextRePayAmount { get; set; }
        public int currenTerm { get; set; }
        public int totalTerm { get; set; }
        public string phoneNumber { get; set; }
        public string orderNum { get; set; }
        public DateTime nextRepayTime { get; set; }
        public int? UserId { get; set; }
    }

    #region API

    public class PayTriggerChangeRepaymentApiRequestVM
    {
        public string currencyType { get; set; }
        public int currentTerm { get; set; }
        public string deeplink { get; set; }
        public string deeplinkPkg { get; set; }
        public string description { get; set; }
        public string deviceTag { get; set; }
        public string imei { get; set; }
        public decimal nextRepayAmt { get; set; }
        public long nextRepayTime { get; set; }
        public string orderNum { get; set; }
        public string phoneNum { get; set; }
        public string relatedMerchant { get; set; }
        public decimal repayedAmt { get; set; }
        public int ruleNum { get; set; }
        public decimal totalAmt { get; set; }
        public int totalTerm { get; set; }
    }


    #endregion

}
