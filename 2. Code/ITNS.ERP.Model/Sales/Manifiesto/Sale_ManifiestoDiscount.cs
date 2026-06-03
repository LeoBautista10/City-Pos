using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class Sale_ManifiestoDiscount:CommonTableTracking
    {
        public Sale_ManifiestoDiscount()
        {
            this.Sale_ManifiestoDiscountItems = new HashSet<Sale_ManifiestoDiscountItems>();
        }

        public int SA_SaleId_FK { get; set; }
        public decimal? TotalAmountDiscount { get; set; }
        public decimal? TotalAmountPersentage { get; set; }

        public virtual Sale Sale { get; set; }
        public virtual ICollection<Sale_ManifiestoDiscountItems> Sale_ManifiestoDiscountItems { get; set; }
    }
}
