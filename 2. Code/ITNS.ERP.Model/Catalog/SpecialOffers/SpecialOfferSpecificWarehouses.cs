using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class SpecialOfferSpecificWarehouses
    {
        public int Id { get; set; }
        public int Cat_SpecialOfferId_FK { get; set; }
        public int WHS_WarehouseId_FK { get; set; }

        public virtual Warehouse Warehouse { get; set; }
        public virtual SpecialOffer SpecialOffer { get; set; }
    }
}
