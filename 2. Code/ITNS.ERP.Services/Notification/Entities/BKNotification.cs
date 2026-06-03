using ITNS.ERP.Model;
using System;
using System.Linq;

namespace ITNS.ERP.Services.Notification.Entities
{
    class BKNotification
    {
        [NotificationEmailField("TbBody")]
        public string TbBody { get; set; }

        [NotificationEmailField("Folio")]
        public string Folio { get; set; }

        [NotificationEmailField("CreateDate")]
        public string CreateDate { get; set; }

        [NotificationEmailField("BankReferent")]
        public string BankReferent { get; set; }

        [NotificationEmailField("Concept")]
        public string Concept { get; set; }

        [NotificationEmailField("Deposit")]
        public string  Deposit { get; set; }


        public BKNotification(BankTransaction bt)
        {
            this.Folio = string.Format("{0}{1}  ", bt.Bank.Company.CompanyStartFolio.PrefixBankTran, bt.Folio.ToString("0000"));
            this.CreateDate = bt.Date_Bank.Value.ToShortDateString();
            this.BankReferent = bt.BankReferent;
            this.Concept = bt.Concept;
            this.Deposit = string.Format("{0:n2}", (bt.Deposit + bt.Withdraw));
        }

        public BKNotification() { }
    }
}
