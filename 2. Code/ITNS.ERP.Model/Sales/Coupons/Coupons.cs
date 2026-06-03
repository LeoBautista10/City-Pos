using ITNS.ERP.Model.System.enums.Retail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class Coupons:CommonTableTrackingWithId
    {
        public Coupons()
        {
            this.SA_POSPaymentsMethod = new HashSet<SA_POSPaymentsMethod>();
        }

        public int Cat_CompanyId_FK { get; set; }
        public int? WHS_WarehouseId_FK { get; set; }
        public int Code { get; set; }
        public decimal Amount { get; set; }//monto del cupon, cuando es % se llena hasta que se usa(para saber cual fue el valor final)
        public decimal AmountPercentage { get; set; }//solo se usa par aindicar el % del cupon
        public bool Percentage { get; set; }
        public DateTime DateStart { get; set; }
        public DateTime DateEnd { get; set; }
        public bool Used { get; set; }
        public int? SA_POS_OririginId_FK { get; set; }
        public bool Discount { get; set; }
        public FinancialCompanies? OnlyValidForSaleWithFinancial  { get; set; }
        public string CustomerPhoneNumber { get; set; }

        public virtual Company Company { get; set; }
        public virtual SA_POS SA_POS { get; set; }
        public virtual Warehouse Warehouse { get; set; }
        public virtual User User { get; set; }
        public virtual ICollection<SA_POSPaymentsMethod> SA_POSPaymentsMethod { get; set; }
    }
}
