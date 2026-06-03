using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class MassTransferItem : CommonTableTrackingWithId
    {
        public MassTransferItem()
        {
            this.MassTransferAdjustment = new HashSet<MassTransferAdjustment>();
        }

        public int Tran_MassTransferId_FK { get; set; }
        public int WHS_Start_WarehouseLotItemId_FK { get; set; }
        public int? WHS_End_WarehouseLotItemId_FK { get; set; }
        public int  Sys_TypeProductMassTransferId_FK { get; set; }
        public decimal Quantity { get; set; }
        public decimal RealQuantity { get; set; }
        public decimal Difference { get; set; }


        public virtual MassTransfer MassTransfer { get; set; }
        public virtual Warehouse_LotItem Warehouse_LotItem_Start { get; set; }
        public virtual Warehouse_LotItem Warehouse_LotItem_End { get; set; }
        public virtual TypeProductMassTransfer TypeProductMassTransfer { get; set; }
        public virtual ICollection<MassTransferAdjustment> MassTransferAdjustment { get; set; }
    }
}