using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class BarCodesFromProviders:CommonCat
    {
        public BarCodesFromProviders()
        {
            this.ItemBarcodes = new HashSet<ItemBarcodes>();
        }
        public virtual Company  Company { get; set; }

        public virtual ICollection<ItemBarcodes> ItemBarcodes { get; set; }
    }
}
