using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class RetailPaymentMethod: CommonCat
    {
        public RetailPaymentMethod()
        {
            this.RetailTypeSalePaymentMethods = new HashSet<RetailTypeSalePaymentMethods>();
            this.SA_POSPaymentsMethod = new HashSet<SA_POSPaymentsMethod>();
            this.BoxCutItem = new HashSet<BoxCutItem>();
            this.ArqueoItem = new HashSet<ArqueoItem>();
            this.BankTransaction = new HashSet<BankTransaction>();
        }
        public bool RequireReference { get; set; }
        public bool RequireVoucher { get; set; }
        public bool TpbRequired { get; set; }
        public bool FolioIneRequired { get; set; }
        public int Cat_CurrencyId_FK { get; set; }
        public bool ReturnFolioRequired { get; set; }
        public bool PaymentIsElectronic { get; set; } = false;
        public bool IsStringReference { get; set; }
        public bool ItsCoupon { get; set; }
        public bool ItsClubPago { get; set; }
        public bool ConcilationBC { get; set; }
        public decimal? LimitPerPayment { get; set; }
        public virtual Company Company { get; set; }
        public virtual Currency Currency { get; set; } 
        public virtual ICollection<BankTransaction> BankTransaction { get; set; }
        public virtual ICollection<RetailTypeSalePaymentMethods> RetailTypeSalePaymentMethods { get; set; }
        public virtual ICollection<SA_POSPaymentsMethod> SA_POSPaymentsMethod { get; set; }
        public virtual ICollection<BoxCutItem> BoxCutItem { get; set; }
        public virtual ICollection<ArqueoItem> ArqueoItem { get; set; }
    }
    
}
