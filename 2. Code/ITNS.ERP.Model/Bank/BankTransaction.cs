using ITNS.ERP.Model.System.enums.Bank;
using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class BankTransaction : CommonTableTrackingWithId
    {
        public BankTransaction()
        {
            this.PPTransactionInvoice = new HashSet<PPTransactionInvoice>();
            this.TransactionInvoice = new HashSet<CFDI_TransactionInvoice>();
            this.PPTransactionDevolution = new HashSet<PPTransactionDevolution>();
            this.Bank_File = new HashSet<Bank_File>();
            this.BankTransactionDestinations = new HashSet<BankTransaction>();
            this.BoxCutTransaction = new HashSet<BoxCutTransaction>();
            this.Kpi_CenterCostExp = new HashSet<Kpi_CenterCostExp>();
        }
        
        public string BankReferent { get; set; }
        public string Concept { get; set; }
        public decimal Deposit { get; set; }
        public decimal Withdraw { get; set; }
        public decimal Balance { get; set; }
        public int Cat_BankId_FK { get; set; }
        public int Folio { get; set; }
        public int Cat_TypeTransactionId_FK { get; set; }
        public bool Concilation { get; set; }
        public int? User_ConcilationId_FK { get; set; }
        public DateTime? Date_Concilation { get; set; }
        public DateTime? Date_Bank { get; set; }
        public int? Cat_AccountId_FK { get; set; }
        public int? Cat_BankDesId_FK { get; set; }
        public decimal? ExchangeRate { get; set; }

        public string OperationNumber { get; set; }
        public int? CFDI_InvoiceId_FK { get; set; }
        public bool Ch_Cancel { get; set; }
        public int? Cat_ProviderId_FK { get; set; }
        public int? PO_PurchaseOrderId_FK { get; set; }
        public int? Val_ValeId_FK { get; set; }
        public StatusTransaction Status { get; set; }

        public StatusTransaction StatusEX { get; set; }
        public string Observation { get; set; }

        public int? BankTrasactionDestinationId_FK { get; set; }
        public int? Sys_SAT_WayToPayId_FK { get; set; }
        public int? Cat_RetailPaymentMethodId_FK { get; set; }
          
        public int? UserAuthorizationId_Fk { get; set; }
        public string CommentsAuthorization { get; set; }
        public DateTime? DateAuthorization { get; set; }
        public int? Pol_DiarioId_FK { get; set; }

        public virtual Pol_Diario Pol_Diario { get; set; }

        public virtual User UserAuthorization { get; set; }

        public virtual RetailPaymentMethod RetailPaymentMethod { get; set; }
        public virtual SAT_WayToPay SAT_WayToPay { get; set; }
        public virtual Bank Bank { get; set; }
        public virtual Bank BankDes { get; set; }
        public virtual Account Account { get; set; }
        public virtual User UserCon { get; set; }
        public virtual CFDI_Invoice CFDI_Invoice { get; set; }
        public virtual TypeTransaction TypeTransaction { get; set; }
        public virtual Provider Provider { get; set; }
        public virtual PurchaseOrder PurchaseOrder { get; set; }
        public virtual BankTransaction BankTransactionOrigin { get; set; }
        public virtual Vales Vales { get; set; }
        public virtual ICollection< BankTransaction> BankTransactionDestinations{ get; set; } 

        public virtual ICollection<PPTransactionInvoice> PPTransactionInvoice { get; set; }
        public virtual ICollection<CFDI_TransactionInvoice> TransactionInvoice { get; set; }
        public virtual ICollection<PPTransactionDevolution> PPTransactionDevolution { get; set; }
        public virtual ICollection<Bank_File> Bank_File { get; set; }

        public virtual ICollection<BoxCutTransaction> BoxCutTransaction { get; set; }
        public virtual ICollection<Kpi_CenterCostExp> Kpi_CenterCostExp { get; set; }
    }
}
