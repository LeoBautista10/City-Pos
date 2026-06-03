using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ITNS.ERP.Model
{
    public class Bank_File : CommonTableTrackingWithId
    {
        public Bank_File()
        {
            this.BankTransactionBranch = new HashSet<BankTransactionBranch>();
        }
        public int BK_BankTransactionId_FK { get; set; } 
        public string Name { get; set; }
        public string Comment { get; set; }
        public decimal? Amount { get; set; }
        public int? Cat_TypeInvoiceId_FK { get; set; }
        public bool Wthi_IVA { get; set; }
        public decimal? IVA { get; set; }

        public virtual BankTransaction BankTransaction { get; set; }
        public virtual TypeInvoiceProvider TypeInvoiceProvider { get; set; }
        public virtual ICollection<BankTransactionBranch> BankTransactionBranch { get; set; }

    }
}