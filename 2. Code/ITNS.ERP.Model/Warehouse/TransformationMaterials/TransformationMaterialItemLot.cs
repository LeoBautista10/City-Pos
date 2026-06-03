using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class TransformationMaterialItemLot : CommonTableTrackingWithId
    {
        public TransformationMaterialItemLot() { }

        public int TransformationMaterialItemId_FK { get; set; }
        public int WHS_WarehouseLotItemId_FK { get; set; }
        public decimal Quantity { get; set; }


        public virtual TransformationMaterialItem TransformationMaterialItem { get; set; }
        public virtual Warehouse_LotItem Warehouse_LotItem { get; set; }
    }
}
