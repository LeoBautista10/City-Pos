using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public   class TypeInvoiceProvider : CommonTableTrackingWithId
    {
        public TypeInvoiceProvider()
        {
            this.PPInvoice = new HashSet<PPInvoice>();
            this.PurchaseOrder = new HashSet<PurchaseOrder>();
            this.MassTransfer = new HashSet<MassTransfer>();
            this.Bank_File = new HashSet<Bank_File>();
            this.Kpi_BranchExpense = new HashSet<Kpi_BranchExpense>();
            this.Kpi_EDR_Log = new HashSet<Kpi_EDR_Log>();
        }

        public string Code { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public bool NoExpense { get; set; }

        /// <summary>
        /// Bit para indicar si no aparece en el estado de resultados 
        /// </summary>
        public bool NoEDR { get; set; }
        public int? Cat_AccountExpense_Id_FK { get; set; }
        public int? Cat_ExpenseGroupId_FK { get; set; }


        public virtual ICollection<PPInvoice> PPInvoice { get; set; }
        public virtual ICollection<PurchaseOrder> PurchaseOrder { get; set; }
        public virtual ICollection<MassTransfer> MassTransfer { get; set; }
        public virtual ICollection<Bank_File> Bank_File { get; set; }
        public virtual ICollection<Kpi_BranchExpense> Kpi_BranchExpense { get; set; }
        public virtual Account AccountExpense { get; set; }
        public virtual ICollection<Kpi_EDR_Log> Kpi_EDR_Log { get; set; }
        public virtual OperatingExpenseGroup ExpenseGroup { get; set; }



    }
}