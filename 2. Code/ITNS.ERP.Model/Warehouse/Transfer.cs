using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Transfer : CommonTableTrackingWithId
    {
        public Transfer() 
        { 
            this.Logistic_DesTrans = new HashSet<Logistic_DesTrans>();
        }
        public int Cat_CompanyId_FK { get; set; }
        public int Folio { get; set; }
        public int WHS_Start_WarehouseLotItemId_FK { get; set; }
        public int WHS_End_WarehouseLotItemId_FK { get; set; }
        public decimal Quantity { get; set; }
        public int Admin_UserId_FK { get; set; }


        public virtual Company Company { get; set; }
        public virtual Warehouse_LotItem Warehouse_LotItem_Start { get; set; }
        public virtual Warehouse_LotItem Warehouse_LotItem_End { get; set; }
        public virtual User User { get; set; }
        public virtual ICollection<Logistic_DesTrans> Logistic_DesTrans { get; set; }
    }
}
