using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class Discounts:CommonCat
    {
        public Discounts()
        {
            this.CustomerDiscountItems = new HashSet<CustomerDiscountItems>();
            this.Sale_ManifiestoDiscountItems = new HashSet<Sale_ManifiestoDiscountItems>();
        }
        public virtual Company  Company { get; set; }

        public virtual ICollection<CustomerDiscountItems> CustomerDiscountItems { get; set; }
        public virtual ICollection<Sale_ManifiestoDiscountItems> Sale_ManifiestoDiscountItems { get; set; }
    }
}
