using System;

namespace ITNS.ERP.Model
{
    public class Kpi_CenterCostExp : CommonTableTrackingWithId
    {
        public Kpi_CenterCostExp()
        { }

        public DateTime Date { get; set; } 
        public int Cat_DepId_FK { get; set; }
        public int Cat_AccountId_FK { get; set; }
        public int? PPInvoiceId_FK { get; set; }
        public int? BK_BankTransactionId_FK { get; set; }
        public int? UserId_FK { get; set; }
        public string CenterCost { get; set; }
        public string Comment { get; set; }
        public string PolicyFolio { get; set; }
        public decimal Total { get; set; }

        public virtual BankTransaction BankTransaction { get; set; }
        public virtual PPInvoice PPInvoice { get; set; }
        public virtual Department Department { get; set; }
        public virtual User User { get; set; }
        public virtual Account Account { get; set; }
        public virtual User UserCreate { get; set; }
    }
}
